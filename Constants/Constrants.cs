namespace Asset_Management_System_WebAPI.Constants;

public static class MessageConstants
{
    // User messages
    public const string UserAddedSuccessfully = "User added successfully.";
    public const string UserUpdatedSuccessfully = "User updated successfully.";
    public const string UserDeletedSuccessfully = "User deleted successfully.";
    public const string UserNotFound = "User not found.";

    // Asset messages
    public const string AssetAddedSuccessfully = "Asset added successfully.";
    public const string AssetUpdatedSuccessfully = "Asset updated successfully.";
    public const string AssetDeletedSuccessfully = "Asset deleted successfully.";
   
    public const string AssetNotFound = "Asset not found.";
    public const string AssetAssigned = "Asset is assigned and cannot be deleted.";
    public const string AssetDeleteFailed = "Failed to delete asset.";
    public const string NoAvailableAsset = "All available Assets Found";


    // Asset Assignment messages
    public const string AssetAssignedSuccessfully = "Asset assigned successfully.";
    public const string AssetUnassignedSuccessfully = "Asset unassigned successfully.";
    public const string AssetAssignmentAlreadyExists =
        "This asset is already assigned to this user.";

    // Asset Request messages
    public const string AssetRequestCreatedSuccessfully =
        "Asset request created successfully.";

    public const string AssetRequestApprovedSuccessfully =
        "Asset request approved successfully.";

    public const string AssetRequestRejectedSuccessfully =
        "Asset request rejected successfully.";

    public const string AssetRequestNotFound =
        "Asset request not found.";

    // Common messages
    public const string OperationFailed = "Operation failed.";
    public const string SomethingWentWrong = "Something went wrong.";
}
