# Waher.Networking.XMPP.P2P

Exchange serverless XMPP messages, transfer content over SOCKS5 and add end-to-end encryption to XMPP communications.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.P2P
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` for the connection.

Use `XmppServerlessMessaging` for direct peer communication. For encrypted communication, configure `EndpointSecurity` with your XMPP client and desired security strength. Include the assemblies for the algorithms your peers use in the type inventory.

## Algorithms

The XMPP encryption stack includes ML-KEM, ML-DSA, ECDSA, EdDSA, ECDH, RSA, AES, ChaCha20 and Poly1305. The available curves include NIST P-192, P-224, P-256, P-384 and P-521, Curve25519, Curve448, Edwards25519, Edwards448 (Goldilocks), and Brainpool P-160, P-192, P-224, P-256, P-320, P-384 and P-512.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.P2P)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
