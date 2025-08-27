using System;

namespace Ambev.DeveloperEvaluation.Domain.ValueObjects
{
    public record ExternalIdentity(Guid Id, string? Code, string Name);
}