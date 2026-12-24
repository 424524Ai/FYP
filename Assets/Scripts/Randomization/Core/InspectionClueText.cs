// Formats existing immutable fragments without generating values or changing shared item assets.
namespace EscapeTheOffice.Randomization
{
    public enum InspectionClueSource { FirstTwoDigits = 0, LastTwoDigits = 1, DepartmentHint = 2 }

    public static class InspectionClueText
    {
        public static bool TryFormat(RunConfiguration configuration, InspectionClueSource source, out string text)
        {
            text = null;
            if (configuration == null || configuration.Seed < 0 ||
                configuration.GeneratorVersion != ConfigurationVersions.Generator ||
                configuration.RulesVersion != ConfigurationVersions.Rules ||
                configuration.CatalogueVersion != ConfigurationVersions.Catalogue ||
                configuration.ScenarioId != ConfigurationVersions.CurrentScenario ||
                !RunConfigurationValidator.IsPassword(configuration.ManagerKeypadPassword) ||
                !RunConfigurationValidator.IsPassword(configuration.AccessCardContainerPassword) ||
                configuration.ManagerKeypadPassword == configuration.AccessCardContainerPassword ||
                configuration.FirstTwoDigits != configuration.ManagerKeypadPassword.Substring(0, 2) ||
                configuration.LastTwoDigits != configuration.ManagerKeypadPassword.Substring(2, 2)) return false;
            string label, fragment;
            switch (source)
            {
                case InspectionClueSource.FirstTwoDigits:
                    label = "First two digits: "; fragment = configuration.FirstTwoDigits; break;
                case InspectionClueSource.LastTwoDigits:
                    label = "Last two digits: "; fragment = configuration.LastTwoDigits; break;
                case InspectionClueSource.DepartmentHint:
                    if (!RunConfigurationValidator.IsDepartmentClueValid(configuration.DepartmentClue, configuration.FirstTwoDigits))
                        return false;
                    text = "Manager's Office\nAccess Code - Part A\nDepartment:\n" +
                        Departments.NameFor(configuration.DepartmentClue.TargetDepartmentId) +
                        "\nUse its code from the\nReception directory.";
                    return true;
                default: return false;
            }
            text = "Manager's Office\nDoor access code\n" + label + fragment;
            return true;
        }
    }
}
