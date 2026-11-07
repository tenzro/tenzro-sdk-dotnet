# Tenzro .NET SDK

The official Tenzro SDK for .NET: an async JSON-RPC client for the [Tenzro Network](https://tenzro.com) (chain id 13380, `0x3444`), targeting `net8.0` and `netstandard2.1` for Unity.

## Install

Not yet published to NuGet.org — clone and reference the project until it is:

```sh
git clone https://github.com/tenzro/tenzro-sdk-dotnet
dotnet add <your.csproj> reference tenzro-sdk-dotnet/src/Tenzro.Sdk/Tenzro.Sdk.csproj
```

## Quickstart

```csharp
using Tenzro.Sdk;

using var http = new HttpClient();
var client = new TenzroClient(http, new Uri("http://127.0.0.1:28545"));
Console.WriteLine(await client.GetChainIdAsync());
Console.WriteLine(await client.GetBalanceAsync("0x0000000000000000000000000000000000000001"));
```

Run the example: `dotnet run --project examples/Console -- http://127.0.0.1:28545`

## Methods

`TenzroClient` is async throughout (`System.Text.Json`, an injectable `HttpClient`):

| Method | RPC |
|---|---|
| `GetChainIdAsync` | `eth_chainId` |
| `GetBlockNumberAsync` | `tenzro_blockNumber` |
| `GetPeerCountAsync` | `tenzro_peerCount` |
| `GetGasPriceAsync` | `eth_gasPrice` |
| `GetBalanceAsync(address)` | `eth_getBalance` (latest) |
| `CallAsync(method, params)` | any JSON-RPC method, raw result |

Signing is deliberately external: `ISigner` is an interface only, naming Windows TPM/CNG and WebAuthn/Windows Hello in its docs, with no implementation that holds a raw key.

## Unity

`examples/Unity/TenzroBalanceBehaviour.cs` shows the usage pattern for a Unity `MonoBehaviour`; the `netstandard2.1` target is built for this.

## Compatibility

xUnit tests pass against a live Tenzro node on `net8.0` (chain id, block/peer-count/gas reads, balance, typed RPC errors). `netstandard2.1` compiles but hasn't been exercised in a runtime or inside Unity yet. Not yet on NuGet.org. Transactions, signing, websockets and the REST `/status` endpoint (served on a different port than JSON-RPC) aren't implemented yet.

## Tests

```sh
dotnet test                                   # offline tests only; live tests return early
TENZRO_RPC_URL=http://127.0.0.1:28545 TENZRO_EXPECTED_CHAIN_ID=13380 dotnet test
```

## Links

[tenzro-network](https://github.com/tenzro/tenzro-network) (the protocol and node) and the other official SDKs in the [tenzro](https://github.com/tenzro) organization (TypeScript, Rust, Python, Go, C/C++, Swift, Kotlin).

License: Apache-2.0.
