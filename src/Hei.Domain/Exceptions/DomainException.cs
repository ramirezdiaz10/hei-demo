// src/Hei.Domain/Exceptions/DomainException.cs
namespace Hei.Domain.Exceptions;

/// <summary>Excepción base para errores de reglas de negocio del dominio.</summary>
public class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string code, string message) : base(message)
    {
        Code = code;
    }
}

/// <summary>Excepción cuando no se encuentra una entidad.</summary>
public class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entityType, Guid id)
        : base("ENTITY_NOT_FOUND", $"No se encontró {entityType} con ID {id}.")
    {
    }
}

/// <summary>Excepción de regla de negocio violada.</summary>
public class BusinessRuleException : DomainException
{
    public BusinessRuleException(string code, string message) : base(code, message)
    {
    }
}

/// <summary>Excepción cuando la evaluación no puede cerrarse.</summary>
public class AssessmentClosureException : DomainException
{
    public IReadOnlyList<string> Violations { get; }

    public AssessmentClosureException(IReadOnlyList<string> violations)
        : base("ASSESSMENT_CLOSURE_FAILED",
            $"La evaluación no puede cerrarse. Violaciones: {string.Join("; ", violations)}")
    {
        Violations = violations;
    }
}
