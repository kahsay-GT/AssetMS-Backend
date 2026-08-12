namespace AssetMS.Domain.Enums;

public enum AuditAction
{
    LoginSuccess = 1,
    LoginFailure = 2,
    Logout = 3,
    UserCreated = 4,
    UserUpdated = 5,
    UserDeactivated = 6,
    UserReactivated = 7,
    RoleAssigned = 8,
    RoleRemoved = 9,
    OrganizationUnitCreated = 10,
    OrganizationUnitUpdated = 11,
    OrganizationUnitArchived = 12,
    OrganizationUnitMoved = 13,
    AssetCreated = 14,
    AssetUpdated = 15,
    AssetArchived = 16,
    AssetAssigned = 17,
    AssetStatusChanged = 18,
    DocumentUploaded = 19,
    DocumentDeleted = 20,
    CategoryCreated = 21,
    CategoryUpdated = 22,
    CategoryArchived = 23
}
