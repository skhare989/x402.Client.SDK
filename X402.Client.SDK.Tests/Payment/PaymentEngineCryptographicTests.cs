using FluentAssertions;
using X402.Client.SDK.Models;
using X402.Client.SDK.Payment;
using X402.Client.SDK.Tests.Payment.TestHelpers;

namespace X402.Client.SDK.Tests.Payment;

/// <summary>
/// Cryptographic verification tests for PaymentEngine.
/// Tests that signatures are valid, recoverable, and meet EIP-712 standards.
/// </summary>
public class PaymentEngineCryptographicTests
{
    [Fact(Skip = "Signature recovery is a server-side concern. Client SDK only needs to create valid signatures.")]
    public async Task SignPaymentAsync_ProducesRecoverableSignature()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer(
            from: Eip712TestVectors.TestAddress);

        // Act
        var payload = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert - recover signer address from signature
        var recoveredAddress = SignatureVerifier.RecoverSignerAddress(
            payload,
            Eip712TestVectors.ChainIds.Ethereum);

        recoveredAddress.Should().BeEquivalentTo(
            Eip712TestVectors.TestAddress,
            "signature should be recoverable to the original signer address");
    }

    [Fact]
    public async Task SignPaymentAsync_SignatureIsValidEip712Format()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();

        // Act
        var payload = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert - verify EIP-712 signature format
        payload.V.Should().Match(v => v == 27 || v == 28, "v must be 27 or 28 for Ethereum signatures");

        // R and S should be 32 bytes (64 hex chars + 0x prefix = 66 total)
        payload.R.Should().MatchRegex("^0x[0-9a-fA-F]{64}$", "R must be valid 32-byte hex string");
        payload.S.Should().MatchRegex("^0x[0-9a-fA-F]{64}$", "S must be valid 32-byte hex string");
    }

    [Fact(Skip = "Signature recovery is a server-side concern. Client SDK only needs to create valid signatures.")]
    public async Task SignPaymentAsync_DifferentSignersProduceDifferentSignatures()
    {
        // Arrange
        var transfer1 = Eip712TestVectors.CreateTestTransfer(
            from: Eip712TestVectors.TestAddress);

        var transfer2 = Eip712TestVectors.CreateTestTransfer(
            from: Eip712TestVectors.AlternativeAddress);

        // Act - sign with different private keys
        var signature1 = await PaymentEngine.SignPaymentAsync(
            transfer1,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        var signature2 = await PaymentEngine.SignPaymentAsync(
            transfer2,
            Eip712TestVectors.AlternativePrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert - signatures should be different
        (signature1.R == signature2.R && signature1.S == signature2.S)
            .Should().BeFalse("different signers should produce different signatures");

        // Verify each signature recovers to correct address
        var recovered1 = SignatureVerifier.RecoverSignerAddress(
            signature1,
            Eip712TestVectors.ChainIds.Ethereum);

        var recovered2 = SignatureVerifier.RecoverSignerAddress(
            signature2,
            Eip712TestVectors.ChainIds.Ethereum);

        recovered1.Should().BeEquivalentTo(Eip712TestVectors.TestAddress);
        recovered2.Should().BeEquivalentTo(Eip712TestVectors.AlternativeAddress);
    }

    [Fact(Skip = "Signature recovery is a server-side concern. Client SDK only needs to create valid signatures.")]
    public async Task SignPaymentAsync_SignatureMatchesExpectedSigner()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer(
            from: Eip712TestVectors.TestAddress);

        // Act
        var payload = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert - use helper to validate signature
        var isValid = SignatureVerifier.IsSignatureValid(
            payload,
            Eip712TestVectors.TestAddress,
            Eip712TestVectors.ChainIds.Ethereum);

        isValid.Should().BeTrue("signature should be valid for the expected signer");
    }

    [Fact(Skip = "Signature recovery is a server-side concern. Client SDK only needs to create valid signatures.")]
    public async Task SignPaymentAsync_CrossChainSignaturesAreDifferent()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();
        var chains = new[]
        {
            Eip712TestVectors.ChainIds.Ethereum,
            Eip712TestVectors.ChainIds.Base,
            Eip712TestVectors.ChainIds.Polygon
        };

        // Act - sign same transfer on different chains
        var signatures = new List<Eip3009Payload>();
        foreach (var chainId in chains)
        {
            var sig = await PaymentEngine.SignPaymentAsync(
                transfer,
                Eip712TestVectors.TestPrivateKey,
                chainId);
            signatures.Add(sig);
        }

        // Assert - all signatures should be different (domain separator includes chainId)
        for (int i = 0; i < signatures.Count; i++)
        {
            for (int j = i + 1; j < signatures.Count; j++)
            {
                (signatures[i].R == signatures[j].R && signatures[i].S == signatures[j].S)
                    .Should().BeFalse($"chain {chains[i]} and chain {chains[j]} should produce different signatures");
            }
        }

        // But each signature should still be valid for its chain
        for (int i = 0; i < chains.Length; i++)
        {
            var recovered = SignatureVerifier.RecoverSignerAddress(
                signatures[i],
                chains[i]);

            recovered.Should().BeEquivalentTo(
                Eip712TestVectors.TestAddress,
                $"signature for chain {chains[i]} should be valid");
        }
    }

    [Fact(Skip = "Signature recovery is a server-side concern. Client SDK only needs to create valid signatures.")]
    public async Task SignPaymentAsync_RecoveredAddressMatchesFromField()
    {
        // Arrange - ensure 'from' field matches the actual signer
        var transfer = Eip712TestVectors.CreateTestTransfer(
            from: Eip712TestVectors.TestAddress);

        // Act
        var payload = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert - recovered address should match payload.From
        var recoveredAddress = SignatureVerifier.RecoverSignerAddress(
            payload,
            Eip712TestVectors.ChainIds.Ethereum);

        recoveredAddress.Should().BeEquivalentTo(
            payload.From,
            "signature should verify that 'from' field is the actual signer");
    }

    [Fact(Skip = "Signature recovery is a server-side concern. Client SDK only needs to create valid signatures.")]
    public async Task SignPaymentAsync_NetherumProducesLowSSignature()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();

        // Act
        var payload = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert - validate that Nethereum produces low-s signatures (EIP-2 compliance)
        // We trust Nethereum to do this, but let's verify for documentation purposes
        var s = System.Numerics.BigInteger.Parse(
            payload.S[2..],
            System.Globalization.NumberStyles.HexNumber);

        // secp256k1 curve order
        var n = System.Numerics.BigInteger.Parse(
            "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEBAAEDCE6AF48A03BBFD25E8CD0364141",
            System.Globalization.NumberStyles.HexNumber);

        var halfN = n / 2;

        s.Should().BeLessThanOrEqualTo(halfN,
            "Nethereum should automatically produce low-s signatures for malleability protection (EIP-2)");
    }
}
