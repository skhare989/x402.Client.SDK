# x402 .NET SDK - MVP Scope Document

---

## Document Purpose
Define the Minimum Viable Product (MVP) for the x402 .NET Client SDK - the smallest version that delivers real value to developers.

**Version**: 1.0  
**Last Updated**: November 14, 2025  
**Status**: Draft for Review

---

## 1. MVP Vision & Goals

### Vision Statement
*"Enable .NET developers to consume x402-protected APIs with 10 lines of code instead of 200."*

### Primary Goal
Get a working SDK into developers' hands that:
- ✅ Makes paid API calls possible
- ✅ Handles the payment flow automatically
- ✅ Works in at least one common scenario (server-to-server)
- ✅ Can be validated with real x402 APIs

### Success Criteria
1. A developer can install via NuGet
2. Make their first successful paid API call in < 10 minutes
3. The SDK handles 80% of common use cases
4. Zero production incidents in first month of beta

### Non-Goals for MVP
- ❌ Support every wallet type (focus on one)
- ❌ Advanced analytics dashboard
- ❌ Perfect documentation (good enough to start)
- ❌ Support every .NET version (focus on .NET 8+)

---

## 2. Target User for MVP

### Primary Persona: Backend Developer

**Name**: Sarah  
**Context**: Building ASP.NET Core APIs that call other paid APIs  
**Scenario**: Server-to-server integration, no browser involvement  
**Pain**: Needs to integrate paid APIs but doesn't want to deal with crypto complexity  

**Why this persona first?**
- Simplest scenario (no browser/mobile complexity)
- Most common use case for API integration
- Can validate the core SDK functionality
- Production-ready use case (real businesses need this)

---

## 2.5. Architecture Overview

### How Our SDK Fits with Liminal's Library

```
┌─────────────────────────────────────────────────────────────────┐
│  CLIENT SIDE (What We're Building)                              │
│                                                                 │
│  ┌───────────────────────────────────────────────────────────┐ │
│  │  Your .NET Application                                    │ │
│  │  • Uses our X402.Client NuGet package                     │ │
│  └───────────────────────────────┬───────────────────────────┘ │
│                                  │                             │
│                    HTTP GET/POST │                             │
│                                  ▼                             │
└─────────────────────────────────────────────────────────────────┘
                                   │
                                   │ HTTP/REST + JSON
                                   │
┌──────────────────────────────────▼──────────────────────────────┐
│  SERVER SIDE (Uses Liminal's Go Library)                        │
│                                                                 │
│  ┌───────────────────────────────────────────────────────────┐ │
│  │  HTTP Endpoint (exposed via grpc-gateway)                 │ │
│  │  • GET /v1/premium/data                                   │ │
│  └───────────────────────────────┬───────────────────────────┘ │
│                                  │                             │
│  ┌───────────────────────────────▼───────────────────────────┐ │
│  │  x402 Payment Middleware                                  │ │
│  │  (github.com/becomeliminal/grpc-gateway-x402)             │ │
│  │  • Checks for X-PAYMENT header                            │ │
│  │  • Verifies payment via facilitator                       │ │
│  │  • Returns 402 if payment needed                          │ │
│  └───────────────────────────────┬───────────────────────────┘ │
│                                  │                             │
│  ┌───────────────────────────────▼───────────────────────────┐ │
│  │  grpc-gateway (HTTP → gRPC translation)                   │ │
│  └───────────────────────────────┬───────────────────────────┘ │
│                                  │                             │
│  ┌───────────────────────────────▼───────────────────────────┐ │
│  │  gRPC Service (internal)                                  │ │
│  │  • GetPremiumData() method                                │ │
│  └───────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────┘
```

### Key Points

1. **Our SDK** = HTTP client that signs payments
2. **Liminal's Library** = Server middleware that verifies payments
3. **They are complementary**, not competitors
4. **We call HTTP endpoints**, not gRPC services
5. **grpc-gateway** handles HTTP→gRPC conversion on the server (we don't deal with this)

### What Each Component Does

| Component | Technology | Purpose |
|-----------|-----------|---------|
| **X402.Client (Our SDK)** | C# / .NET | Creates payment signatures, makes HTTP calls |
| **grpc-gateway-x402** | Go | Protects HTTP endpoints with payment requirements |
| **grpc-gateway** | Go | Converts HTTP/REST to gRPC (internal to server) |
| **Facilitator** | External Service | Verifies signatures, settles on blockchain |

### Communication Flow

```
Your App → HTTP → grpc-gateway-x402 → facilitator → blockchain
   ↑                      ↓
   └──────────────────────┘
        HTTP Response
```

**Important**: Our SDK never talks to the facilitator directly. The server-side middleware does that.

---

## 3. MVP Feature Scope

### ✅ MUST HAVE (In MVP)

#### Core Payment Flow
```
Feature: Make paid API calls via HTTP
As a developer
I want to call an x402-protected HTTP/REST API endpoint
So that I can access paid services from my application

Acceptance Criteria:
- Client makes standard HTTP GET/POST requests
- Automatically detects 402 response (HTTP status code)
- Parses payment requirements from HTTP response headers/body
- Signs payment with provided wallet (EIP-712)
- Retries HTTP request with X-PAYMENT header
- Returns response data on success
- Throws typed exceptions on failure
```

**Implementation Checklist**:
- [ ] X402Client class with GetAsync<T>() and PostAsync<T>()
- [ ] Uses System.Net.Http.HttpClient for HTTP requests
- [ ] Automatic 402 detection and handling
- [ ] Payment requirement parsing from HTTP response (amount, tokens, recipient)
- [ ] Request retry with X-PAYMENT HTTP header
- [ ] Response parsing and deserialization (JSON)
- [ ] Basic error handling

**Note**: This is an HTTP/REST client. We call the HTTP endpoints exposed by grpc-gateway, NOT native gRPC services.

---

#### Private Key Wallet Support
```
Feature: Server-to-server payments
As a backend developer
I want to use a private key to sign payments
So that my server can autonomously pay for API calls

Acceptance Criteria:
- Accept private key as configuration
- Sign EIP-3009 payments correctly
- Support at least Base and Ethereum mainnet
- Sign with EIP-712 typed data
```

**Implementation Checklist**:
- [ ] IWalletProvider interface
- [ ] PrivateKeyWalletProvider implementation
- [ ] EIP-712 typed data signing (using Nethereum)
- [ ] Support for Base mainnet (minimum)
- [ ] Support for Ethereum mainnet
- [ ] GetAddressAsync() implementation
- [ ] SignPaymentAsync() implementation

---

#### Token Selection (Simple)
```
Feature: Automatic token selection
As a developer
I want the SDK to pick a supported token automatically
So that I don't have to choose manually

Acceptance Criteria:
- Selects first available token from accepted list
- Validates user has sufficient balance
- Throws clear error if no valid token found
```

**Implementation Checklist**:
- [ ] Basic token selection (pick first available)
- [ ] Balance checking before payment
- [ ] InsufficientBalanceException with helpful message

---

#### Basic Session Management
```
Feature: Payment caching
As a developer
I want to avoid paying twice for the same resource
So that I don't waste money on duplicate requests

Acceptance Criteria:
- Cache valid payments for 5 minutes (or expiry time)
- Reuse cached payment for same endpoint
- Automatic cache invalidation on expiry
```

**Implementation Checklist**:
- [ ] In-memory payment cache
- [ ] Cache key based on endpoint path
- [ ] Expiry tracking (5-minute default)
- [ ] Automatic cache cleanup

---

#### Error Handling
```
Feature: Clear error messages
As a developer
I want helpful error messages when things fail
So that I can debug issues quickly

Acceptance Criteria:
- Custom exception types for common failures
- Include relevant context in exceptions
- Clear error messages (not generic "500 error")
```

**Implementation Checklist**:
- [ ] X402Exception base class
- [ ] PaymentRequiredException
- [ ] InsufficientBalanceException
- [ ] PaymentVerificationException
- [ ] NetworkNotSupportedException
- [ ] Include context (required amount, available balance, etc.)

---

#### Basic Configuration
```
Feature: Client configuration
As a developer
I want to configure the SDK for my use case
So that it works with my specific needs

Acceptance Criteria:
- Set base URL for API
- Configure wallet provider
- Optional timeout settings
- Optional retry settings
```

**Implementation Checklist**:
- [ ] X402ClientOptions class
- [ ] Base URL configuration
- [ ] Wallet provider injection
- [ ] HttpClient timeout configuration
- [ ] Optional retry policy (simple: 1 retry on failure)

---

#### Testing Support
```
Feature: Mock wallet for testing
As a developer
I want to test my code without real payments
So that I can develop safely and quickly

Acceptance Criteria:
- MockWalletProvider that simulates payments
- No real blockchain interaction
- Configurable behavior (success/failure)
```

**Implementation Checklist**:
- [ ] MockWalletProvider implementation
- [ ] Configurable mock responses
- [ ] No network calls in mock mode

---

#### Basic Documentation
```
Feature: Getting started guide
As a developer
I want clear instructions on how to use the SDK
So that I can integrate it quickly

Acceptance Criteria:
- README with quick start example
- Code examples for common scenarios
- API reference (XML docs)
```

**Implementation Checklist**:
- [ ] README.md with installation instructions
- [ ] Quick start code example (< 20 lines)
- [ ] XML documentation comments on public APIs
- [ ] Basic troubleshooting guide

---

### ❌ MUST NOT HAVE (Not in MVP)

These are explicitly **out of scope** for MVP to keep it focused:

#### Advanced Wallet Support
- ❌ MetaMask integration (requires browser/JS interop)
- ❌ WalletConnect (mobile complexity)
- ❌ Hardware wallet support
- ❌ Multi-signature wallets

**Reasoning**: Server-to-server with private key is simplest and most common. Browser/mobile add significant complexity.

---

#### Advanced Token Selection
- ❌ Cheapest network selection
- ❌ Fastest network selection
- ❌ Custom selection strategies
- ❌ Gas price optimization
- ❌ Multi-chain balance aggregation

**Reasoning**: Simple "first available" is good enough for MVP. Advanced selection is optimization.

---

#### Budget Management
- ❌ Daily spending limits
- ❌ Per-call spending limits
- ❌ Budget alerts/notifications
- ❌ Spending tracking/analytics

**Reasoning**: Nice-to-have safety feature, but not critical for basic functionality.

---

#### Advanced Session Features
- ❌ Persistent cache (disk storage)
- ❌ Cross-process cache sharing
- ❌ Payment pre-warming
- ❌ Batch payment optimization

**Reasoning**: In-memory cache sufficient for MVP. Persistence adds complexity.

---

#### Payment Preparation
- ❌ Offline payment preparation
- ❌ Payment batching
- ❌ Pre-signed payment management

**Reasoning**: Advanced feature for specific use cases (mobile offline). Not needed for server-to-server.

---

#### Analytics & Monitoring
- ❌ Payment history tracking
- ❌ Cost analytics
- ❌ Performance metrics
- ❌ Telemetry/logging infrastructure

**Reasoning**: Developers can add their own logging. Built-in analytics are polish, not core.

---

#### Multi-Platform Support
- ❌ Blazor WebAssembly specific features
- ❌ MAUI specific features
- ❌ Unity support
- ❌ Xamarin support

**Reasoning**: Focus on .NET 8+ console/server apps first. UI platforms add complexity.

---

#### Advanced HTTP Features
- ❌ gRPC transport support
- ❌ WebSocket support
- ❌ GraphQL query support
- ❌ Custom header management

**Reasoning**: REST/HTTP is primary transport for x402. gRPC can come later.

---

#### Enterprise Features
- ❌ Key rotation
- ❌ Multi-tenancy
- ❌ Audit logging
- ❌ Compliance reporting

**Reasoning**: MVP targets individual developers, not enterprise deployment.

---

## 4. Technical Constraints

### Transport Protocol
**This SDK uses HTTP/REST, NOT gRPC.**

The SDK is an **HTTP client** that:
- ✅ Makes standard HTTP GET/POST requests
- ✅ Uses `HttpClient` (.NET's built-in HTTP client)
- ✅ Sends/receives JSON payloads
- ✅ Calls HTTP endpoints exposed by grpc-gateway

**What is grpc-gateway?**
- The server-side Go library (`grpc-gateway-x402`) uses grpc-gateway to expose gRPC services as HTTP/REST endpoints
- Our SDK calls these HTTP endpoints, NOT the underlying gRPC services
- From our perspective, we're just calling regular REST APIs with payment headers

**Why HTTP and not gRPC for MVP?**
- Simpler implementation (just `HttpClient`)
- Universal compatibility (works everywhere)
- Easy debugging (curl, Postman, browser tools)
- No protobuf definitions or code generation needed
- Lower barrier to entry for developers

**Future Consideration**: Native gRPC transport could be added in v2.0+ as an advanced feature.

### Must Support
- ✅ .NET 8.0 or higher
- ✅ Windows, Linux, macOS
- ✅ x64 and ARM64

### Dependencies
- ✅ Nethereum (for EIP-712 signing)
- ✅ System.Text.Json (for JSON parsing)
- ✅ System.Net.Http (built-in HTTP client)
- ✅ No gRPC dependencies

### Performance Requirements
- Payment signing: < 100ms
- Full request cycle: < 2 seconds (including blockchain)
- Memory: < 50MB for typical usage

### Security Requirements
- Private keys never logged or exposed
- HTTPS only for API calls
- Secure random nonce generation

---

## 5. MVP Development Phases

### Phase 1: Core (Week 1)
**Goal**: Basic payment flow works end-to-end

**Deliverables**:
- [ ] X402Client basic implementation
- [ ] PrivateKeyWalletProvider
- [ ] 402 detection and parsing
- [ ] Payment signing (EIP-712)
- [ ] Request retry with payment
- [ ] Basic error handling

**Validation**: Can make one successful paid API call

---

### Phase 2: Reliability (Week 2)
**Goal**: Handle edge cases and errors

**Deliverables**:
- [ ] All custom exception types
- [ ] Balance checking
- [ ] Token selection logic
- [ ] Payment caching
- [ ] Unit tests (>80% coverage)

**Validation**: Handles failures gracefully

---

### Phase 3: Developer Experience (Week 3)
**Goal**: Make it easy to use

**Deliverables**:
- [ ] MockWalletProvider
- [ ] XML documentation
- [ ] README with examples
- [ ] Sample console app
- [ ] NuGet package configuration

**Validation**: Another developer can integrate in < 10 minutes

---

### Phase 4: Polish & Release (Week 4)
**Goal**: Ready for public beta

**Deliverables**:
- [ ] Integration tests with real x402 API
- [ ] Troubleshooting guide
- [ ] GitHub repository setup
- [ ] NuGet package published
- [ ] Blog post announcing release

**Validation**: Public beta with 5-10 early adopters

---

## 6. Example Usage (MVP)

This is what developers should be able to do with the MVP:

```csharp
using X402.Client;
using X402.Client.Wallet;

// 1. Configure wallet (one-time setup)
var wallet = new PrivateKeyWalletProvider(
    privateKey: Environment.GetEnvironmentVariable("PRIVATE_KEY")!
);

// 2. Create client (HTTP client pointing to REST API)
var client = new X402Client("https://api.example.com", wallet);

// 3. Make paid API call (automatic payment handling)
// This makes an HTTP GET request to the REST endpoint
try
{
    var joke = await client.GetAsync<JokeResponse>("/v1/premium/joke");
    Console.WriteLine($"Joke: {joke.Text}");
}
catch (InsufficientBalanceException ex)
{
    Console.WriteLine($"Need {ex.RequiredAmount} {ex.TokenSymbol}");
    Console.WriteLine($"Current balance: {ex.CurrentBalance}");
}
catch (PaymentRequiredException ex)
{
    Console.WriteLine($"Payment required: {ex.Amount} {ex.Currency}");
}
catch (X402Exception ex)
{
    Console.WriteLine($"Payment error: {ex.Message}");
}

// That's it! SDK handled:
// - Detecting 402 HTTP response
// - Parsing payment requirements from HTTP headers/body
// - Signing payment with wallet (EIP-712)
// - Retrying HTTP request with X-PAYMENT header
// - Caching for future calls
```

**What Happens Behind the Scenes**:
```
1. SDK: HTTP GET https://api.example.com/v1/premium/joke
2. Server: HTTP 402 Payment Required
   Headers: X-Payment-Required: {...payment details...}
3. SDK: Signs payment locally (EIP-712 signature)
4. SDK: HTTP GET https://api.example.com/v1/premium/joke
   Headers: X-PAYMENT: <signature>
5. Server: Verifies payment, returns data
6. Server: HTTP 200 OK + joke data
   Headers: X-PAYMENT-RESPONSE: {...payment receipt...}
7. SDK: Returns JokeResponse to your code
```

**Note**: The API server may use gRPC internally (via grpc-gateway), but our SDK only sees HTTP/REST endpoints.

---

## 7. Out of Scope (Future Versions)

These are good ideas but explicitly deferred to post-MVP:

### Version 2.0 Features
- MetaMask integration (Blazor)
- WalletConnect integration (Mobile)
- Advanced token selection strategies
- Budget management
- Payment analytics

### Version 2.5 Features
- gRPC transport support
- Payment batching
- Persistent cache
- Multi-signature support

### Version 3.0 Features
- Enterprise features (audit logs, compliance)
- Dashboard UI
- Multi-tenancy
- Advanced monitoring

---

## 8. Success Metrics for MVP

### Technical Metrics
- ✅ Unit test coverage: >80%
- ✅ Integration test: 1 end-to-end scenario passing
- ✅ Zero critical bugs in beta
- ✅ API surface: <20 public methods

### User Metrics
- ✅ Time to first success: <10 minutes
- ✅ Code reduction: >90% vs manual implementation
- ✅ 5+ beta testers successfully integrate
- ✅ 0 blockers reported in first week

### Quality Metrics
- ✅ Documentation exists for all public APIs
- ✅ README has working example
- ✅ Package published to NuGet
- ✅ GitHub repo has clear contribution guidelines

---

## 9. Risk Assessment

### High Risk
**Risk**: EIP-712 signing implementation is incorrect  
**Mitigation**: Test against known x402 APIs early, use Nethereum library  
**Contingency**: Fall back to simpler signing method if needed

**Risk**: x402 protocol changes during development  
**Mitigation**: Lock to current spec, monitor Liminal GitHub  
**Contingency**: Version SDK to match protocol versions

### Medium Risk
**Risk**: No real x402 APIs available for testing  
**Mitigation**: Contact Liminal team, use their examples  
**Contingency**: Build mock server for testing

**Risk**: MVP scope creeps with "just one more feature"  
**Mitigation**: This document! Refer back constantly  
**Contingency**: Cut features ruthlessly, ship MVP first

### Low Risk
**Risk**: .NET developers don't need this  
**Mitigation**: Validate with community before building  
**Contingency**: Pivot to different target audience

---

## 10. Definition of Done

The MVP is complete when:

- [ ] All "Must Have" features implemented
- [ ] Unit tests passing (>80% coverage)
- [ ] At least 1 integration test with real x402 API passing
- [ ] Documentation complete (README + XML docs)
- [ ] Example console app works
- [ ] NuGet package builds successfully
- [ ] 3+ external developers successfully integrate
- [ ] No critical bugs reported

---

## 11. Next Steps

After MVP scope is approved:

1. **Set up project structure** - Create GitHub repo, solution, projects
2. **Implement Phase 1** - Core payment flow
3. **Test with real API** - Validate against Liminal's jokes API
4. **Iterate on feedback** - Adjust based on early testing
5. **Complete Phases 2-4** - Reliability, DX, Polish
6. **Public beta** - Announce and gather feedback

---

## Appendix A: MVP vs Full Comparison

| Feature | MVP | Full Version |
|---------|-----|--------------|
| **Payment Flow** | ✅ Automatic | ✅ Automatic |
| **Private Key Wallet** | ✅ Yes | ✅ Yes |
| **MetaMask** | ❌ No | ✅ Yes |
| **WalletConnect** | ❌ No | ✅ Yes |
| **Token Selection** | ✅ First available | ✅ Smart selection |
| **Budget Limits** | ❌ No | ✅ Yes |
| **Analytics** | ❌ No | ✅ Yes |
| **Payment Caching** | ✅ In-memory | ✅ Persistent |
| **Error Handling** | ✅ Basic | ✅ Comprehensive |
| **Documentation** | ✅ Good enough | ✅ Comprehensive |
| **Testing Support** | ✅ Mock wallet | ✅ Full test suite |
| **Time to Build** | 4 weeks | 12+ weeks |

---

## Appendix B: Code Structure (MVP)

```
X402.Client/
├── X402.Client/
│   ├── X402Client.cs                    # Main entry point
│   ├── X402ClientOptions.cs             # Configuration
│   ├── Models/
│   │   ├── PaymentRequirement.cs
│   │   ├── TokenOption.cs
│   │   ├── PreparedPayment.cs
│   │   └── PaymentResponse.cs
│   ├── Wallet/
│   │   ├── IWalletProvider.cs
│   │   ├── PrivateKeyWalletProvider.cs
│   │   └── MockWalletProvider.cs
│   ├── Payment/
│   │   ├── PaymentEngine.cs
│   │   └── TokenSelector.cs
│   ├── Session/
│   │   ├── ISessionManager.cs
│   │   └── InMemorySessionManager.cs
│   └── Exceptions/
│       ├── X402Exception.cs
│       ├── PaymentRequiredException.cs
│       ├── InsufficientBalanceException.cs
│       └── PaymentVerificationException.cs
│
├── X402.Client.Tests/
│   ├── X402ClientTests.cs
│   ├── PaymentEngineTests.cs
│   └── TokenSelectorTests.cs
│
└── Examples/
    └── ConsoleApp/
        └── Program.cs
```

---

**Document Status**: Ready for Review

**Questions for Decision**:
1. Does this MVP scope seem achievable in 4 weeks?
2. Are we targeting the right persona (backend developer)?
3. Any must-have features missing?
4. Any features included that should be cut?

---

**Approval Section**:

- [ ] Scope approved
- [ ] Timeline approved  
- [ ] Technical approach approved
- [ ] Ready to begin Phase 1

**Approved by**: _______________  
**Date**: _______________