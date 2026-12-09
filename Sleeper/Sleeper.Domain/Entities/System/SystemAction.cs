using Sleeper.Domain.Enums.System;
using System;

namespace Sleeper.Domain.Entities.System
{
    public sealed record SystemAction
    {
        public SystemActionKind Kind { get; }
        public string? Command { get; }

        public SystemAction(SystemActionKind kind, string? command = null)
        {
            if (kind == SystemActionKind.Custom && string.IsNullOrWhiteSpace(command))
                throw new ArgumentException("Command must be provided for custom actions.", nameof(command));
            if (kind != SystemActionKind.Custom && command != null)
                throw new ArgumentException("Command must not be provided for non-custom actions.", nameof(command));
            Kind = kind;
            Command = command?.Trim();
        }

    }
}
