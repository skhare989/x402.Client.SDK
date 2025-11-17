# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**X402.Client.SDK** is a .NET Client SDK for the x402 protocol - a framework for consuming APIs protected with payment requirements using blockchain-based payments (EIP-712 signatures). This is the **client-side** library that enables .NET developers to consume x402-protected APIs with minimal code, handling all payment complexity transparently.

**Vision**: Enable developers to consume x402-protected APIs with 10 lines of code instead of 200.

## x402 Protocol Reference

This SDK implements the client-side of the x402 protocol specification. It works in complement with server-side implementations like:
- **Go Server Middleware**: https://github.com/becomeliminal/grpc-gateway-x402/

The protocol defines how HTTP APIs can require blockchain-based micropayments, using:
- HTTP 402 Payment Required responses
- EIP-712 typed data signatures for payment authorization
- X-PAYMENT headers for payment submission

**Role Clarification:**
- **Server libraries** (like the Go middleware above) protect APIs and require payments
- **This SDK** (X402.Client.SDK) consumes those protected APIs and handles payments automatically

## Project Structure

```
x402.NET/
├── x402.NET.slnx                        # Solution file (XML format)
├── X402.Client.SDK/                     # Main SDK library
│   ├── X402.Client.SDK.csproj          # SDK project (targets net10.0)
│   ├── X402Client.cs                   # Main entry point
│   ├── X402ClientOptions.cs            # Configuration
│   ├── Models/                         # Data models
│   │   ├── Enums/                      # Enums for schemes, networks, status
│   │   ├── Constants/                  # Static constants and mappings
│   │   └── Extensions/                 # Extension methods (C# 14 features)
│   ├── Wallet/                         # Wallet providers
│   ├── Payment/                        # Payment engine & token selection
│   ├── Session/                        # Session management & caching
│   └── Exceptions/                     # Custom exceptions
├── X402.Client.SDK.Tests/              # xUnit test project
│   └── X402.Client.SDK.Tests.csproj
└── X402.Examples/                      # Example console applications
    └── X402.Examples.csproj
```

## Build Commands

Build the entire solution:
```bash
dotnet build
```

Build in Release mode:
```bash
dotnet build -c Release
```

Build specific project:
```bash
dotnet build X402.Client.SDK/X402.Client.SDK.csproj
```

Restore dependencies:
```bash
dotnet restore
```

Clean build artifacts:
```bash
dotnet clean
```

## Test Commands

Run all tests:
```bash
dotnet test
```

Run tests with detailed output:
```bash
dotnet test --verbosity normal
```

Run tests with coverage (requires coverlet):
```bash
dotnet test /p:CollectCoverage=true
```

## Run Examples

Run the examples project:
```bash
dotnet run --project X402.Examples/X402.Examples.csproj
```

## Key Dependencies

**X402.Client.SDK:**
- **Nethereum.Web3** (5.0.0) - Ethereum blockchain interactions
- **Nethereum.Signer.EIP712** (5.0.0) - EIP-712 typed data signing

**X402.Client.SDK.Tests:**
- **xUnit** - Testing framework
- **Moq** (4.20.72) - Mocking library
- **FluentAssertions** (8.8.0) - Assertion library

## Architecture

The SDK follows a payment-aware HTTP client pattern:
1. Client makes HTTP request to x402-protected API
2. Server responds with 402 Payment Required + payment details
3. SDK automatically signs payment using EIP-712 (via wallet provider)
4. SDK retries request with X-PAYMENT header
5. Server verifies payment and returns data

**Key Components:**
- **X402Client** - Main HTTP client with automatic 402 handling
- **IWalletProvider** - Interface for signing payments (PrivateKeyWalletProvider, MockWalletProvider)
- **PaymentEngine** - EIP-712 signature generation
- **SessionManager** - In-memory payment caching (5-minute TTL)
- **TokenSelector** - Chooses which token to pay with

## Development Phases

This is an MVP implementation following a 4-week phased approach:
- **Phase 1**: Core payment flow (basic functionality)
- **Phase 2**: Reliability (error handling, balance checking)
- **Phase 3**: Developer experience (tests, mocks, docs, examples)
- **Phase 4**: Polish (integration tests, NuGet package)

## Project Configuration

- **Target Framework**: .NET 10.0 (net10.0)
- **Implicit Usings**: Enabled - common namespaces are automatically imported
- **Nullable Reference Types**: Enabled - null safety features are active
- **Root Namespace**: X402.Client.SDK
- **C# Language Version**: 14.0 - Latest C# features enabled
- use powershell commands always for any file operations etc