using System.Threading;
using System.Threading.Tasks;

namespace Tenzro.Sdk
{
    /// <summary>
    /// Abstraction over a key that can sign for a Tenzro account. The SDK ships NO implementation.
    /// <para>
    /// Intended implementations (none provided or tested here):
    /// a Windows TPM-backed key via CNG (the "Microsoft Platform Crypto Provider", <c>System.Security.Cryptography.CngKey</c>),
    /// and a WebAuthn / Windows Hello (passkey) assertion via the Windows WebAuthn API.
    /// Private key material should never leave the TPM or authenticator.
    /// </para>
    /// <para>The current client does not call a signer: it only performs read-only RPC.</para>
    /// </summary>
    public interface ISigner
    {
        /// <summary>The account address this signer signs for (hex string).</summary>
        string Address { get; }

        /// <summary>Signs <paramref name="message"/> and returns the raw signature bytes.</summary>
        Task<byte[]> SignAsync(byte[] message, CancellationToken cancellationToken = default);
    }
}
