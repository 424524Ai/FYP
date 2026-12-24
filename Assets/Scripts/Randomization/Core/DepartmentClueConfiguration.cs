// Defines immutable cross-reference data and a fixed, versioned department catalogue.
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EscapeTheOffice.Randomization
{
    public sealed class DepartmentDefinition
    {
        public string Id { get; }
        public string Name { get; }
        public DepartmentDefinition(string id, string name) { Id = id; Name = name; }
    }

    public static class Departments
    {
        public static IReadOnlyList<DepartmentDefinition> All { get; } = Array.AsReadOnly(new[]
        {
            new DepartmentDefinition("administration", "Administration"),
            new DepartmentDefinition("finance", "Finance"),
            new DepartmentDefinition("human_resources", "Human Resources"),
            new DepartmentDefinition("operations", "Operations"),
            new DepartmentDefinition("security", "Security"),
            new DepartmentDefinition("technical_support", "Technical Support")
        });
        public static string NameFor(string id) => All.FirstOrDefault(d => d.Id == id)?.Name;
    }

    public sealed class DepartmentCodeAssignment
    {
        public string DepartmentId { get; }
        public string Code { get; }
        public DepartmentCodeAssignment(string departmentId, string code)
        { DepartmentId = departmentId; Code = code; }
    }

    public sealed class DepartmentClueConfiguration
    {
        public string TargetDepartmentId { get; }
        public IReadOnlyList<DepartmentCodeAssignment> Assignments { get; }
        public DepartmentClueConfiguration(string targetDepartmentId, IEnumerable<DepartmentCodeAssignment> assignments)
        {
            TargetDepartmentId = targetDepartmentId;
            Assignments = assignments == null ? null :
                new ReadOnlyCollection<DepartmentCodeAssignment>(new List<DepartmentCodeAssignment>(assignments));
        }
    }
}
