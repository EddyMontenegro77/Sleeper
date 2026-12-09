using Sleeper.Domain.Enums.System;

namespace Sleeper.Domain.Entities.System
{
    public sealed record SystemAction
    {
        public SystemActionKind Kind { get; }

        public SystemAction(SystemActionKind kind)
        {
            Kind = kind;
        }
    }
}
