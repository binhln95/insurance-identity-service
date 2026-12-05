namespace Identity.Application.Common.Interfaces;

/// <summary>Creates unguessable opaque tokens (refresh, reset, verification) and the hash that is stored instead.</summary>
public interface ISecureTokenGenerator
{
    string Generate();

    string Hash(string token);
}
