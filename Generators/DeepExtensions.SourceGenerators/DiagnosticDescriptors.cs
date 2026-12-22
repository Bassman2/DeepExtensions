namespace DeepExtensions.SourceGenerators;

public static class DiagnosticDescriptors
{
    // DeepCopy 01

    public static readonly DiagnosticDescriptor DeepCopyNoPartialModifieryError = new(
            "DEEPGEN0100",
            "DeepCopy target class must be partial",
            "Class '{0}' must be declared 'partial' to support DeepCopy code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);

    // DeepDb 02

    public static readonly DiagnosticDescriptor DeepDbNoPartialModifieryError = new (
            "DEEPGEN0200",
            "DeepDb target class must be partial",
            "Class '{0}' must be declared 'partial' to support DeepDb code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);

    // DeepDiff 03
    
    public static readonly DiagnosticDescriptor DeepDiffNoPartialModifieryError = new(
            "DEEPGEN0300",
            "DeepDiff target class must be partial",
            "Class '{0}' must be declared 'partial' to support DeepDiff code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);

    // DeepDto 04

    // DeepEqual 05

    public static readonly DiagnosticDescriptor DeepEqualNoPartialModifieryError = new(
            "DEEPGEN0500",
            "DeepEqual target class must be partial",
            "Class '{0}' must be declared 'partial' to support DeepEqual code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);

    // DeepLdap 06

    public static readonly DiagnosticDescriptor DeepLdapNoPartialModifieryError = new(
            "DEEPGEN0600",
            "DeepLdap target class must be partial",
            "Class '{0}' must be declared 'partial' to support DeepLdap code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);

    // DeepLog 07

    public static readonly DiagnosticDescriptor DeepLogNoPartialModifieryError = new(
            "DEEPGEN0700",
            "DeepLog target class must be partial",
            "Class '{0}' must be declared 'partial' to support DeepLog code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);

    // DeepMap 08

    public static readonly DiagnosticDescriptor DeepMapNoPartialModifieryError = new(
            "DEEPGEN0800",
            "DeepMap target class must be partial",
            "Class '{0}' must be declared 'partial' to support DeepMap code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);

    // DeepPatch 09

    public static readonly DiagnosticDescriptor DeepPatchNoPartialModifieryError = new(
            "DEEPGEN0900",
            "DeepPatch target class must be partial",
            "Class '{0}' must be declared 'partial' to support DeepPatch code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);

    // DeepReset 10

    public static readonly DiagnosticDescriptor DeepResetNoPartialModifieryError = new(
            "DEEPGEN0100",
            "DeepReset target class must be partial",
            "Class '{0}' must be declared 'partial' to support DeepReset code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);

    // DeepValidate 11

    public static readonly DiagnosticDescriptor DeepValidateNoPartialModifieryError = new(
            "DEEPGEN1100",
            "DeepValidate target class must be partial",
            "Class '{0}' must be declared 'partial' to support DeepValidate code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);

    public static readonly DiagnosticDescriptor DeepValidateNoINotifyDataErrorInfoError = new(
            "DEEPGEN1101",
            "DeepValidate target class must implement INotifyDataErrorInfo or inherit from ObservableValidator",
            "Class '{0}' must implement 'INotifyDataErrorInfo' or inherit from 'ObservableValidator' to support DeepValidate code generation",
            "Usage",
             DiagnosticSeverity.Error,
             true);
}
