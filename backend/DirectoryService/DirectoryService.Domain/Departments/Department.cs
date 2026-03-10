using CSharpFunctionalExtensions;
using DirectoryService.Domain.ValueObjects;
using Path = DirectoryService.Domain.ValueObjects.Path;

namespace DirectoryService.Domain.Departments;

public class Department : Shared.Entity<DepartmentId>
{
    // ef core
    private Department(DepartmentId id)
        : base(id)
    {
    }

    private Department(
        DepartmentId id,
        Name name,
        Identifire identifier,
        DepartmentId? parentId,
        Path path,
        short depth)
        : base(id)
    {
        Name = name;
        Identifier = identifier;
        ParentId = parentId;
        Path = path;
        Depth = depth;
    }

    public Name Name { get; private set; } = null!;

    public Identifire Identifier { get; private set; } = null!;

    public DepartmentId? ParentId { get; private set; }

    public Path Path { get; private set; } = null!;

    public short Depth { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public static Result<Department, string> Create(
        Name name,
        Identifire identifier,
        DepartmentId? parentId,
        Path path,
        short depth)
    {
        return new Department(DepartmentId.NewDepartmentId(), name, identifier, parentId, path, depth);
    }
}