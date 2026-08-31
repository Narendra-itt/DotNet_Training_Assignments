namespace Asset_Management_System_WebAPI.Constants;

public static class MessageConstants
{
    // Authentication messages
    public const string NameRequired = "Name is required.";
    public const string EmailRequired = "Email is required.";
    public const string PasswordRequired = "Password is required.";

    public const string EmailAlreadyExists =
        "An account with this email already exists.";

    public const string InvalidEmailOrPassword =
        "Invalid email or password.";

    public const string AccountCreatedSuccessfully =
        "Account created successfully.";

    public const string SignoutSuccessful =
        "Signout successful. Remove the JWT token from the client.";

    // User messages
    public const string UserAddedSuccessfully =
        "User added successfully.";

    public const string UserUpdatedSuccessfully =
        "User updated successfully.";

    public const string UserDeletedSuccessfully =
        "User deleted successfully.";

    public const string UserNotFound =
        "User not found.";

    // Asset messages
    public const string AssetAddedSuccessfully =
        "Asset added successfully.";

    public const string AssetUpdatedSuccessfully =
        "Asset updated successfully.";

    public const string AssetDeletedSuccessfully =
        "Asset deleted successfully.";

    public const string AssetNotFound =
        "Asset not found.";

    public const string AssetAssigned =
        "Asset is assigned and cannot be deleted.";

    public const string AssetDeleteFailed =
        "Failed to delete asset.";

    public const string NoAvailableAsset =
        "All available Assets Found";

    // Asset validation messages
    public const string AuthorRequiredForBook =
        "Author is required for a book.";

    public const string DateOfPublishRequiredForBook =
        "DateOfPublish is required for a book.";

    public const string ManufacturerRequiredForHardware =
        "Manufacturer is required for hardware.";

    public const string ModelRequiredForHardware =
        "Model is required for hardware.";

    public const string PurchaseDateRequiredForHardware =
        "PurchaseDate is required for hardware.";

    public const string InvalidAssetType =
        "Invalid asset type.";

    // Asset Assignment messages
    public const string AssetAssignedSuccessfully =
        "Asset assigned successfully.";

    public const string AssetUnassignedSuccessfully =
        "Asset unassigned successfully.";

    public const string AssetAssignmentAlreadyExists =
        "This asset is already assigned to this user.";

    public const string AssetNotFoundWithId =
    "Asset with ID {0} was not found.";

    public const string UserNotFoundWithId =
        "User with ID {0} was not found.";

    public const string AssetAlreadyAssignedWithId =
        "Asset with ID {0} is already assigned.";

    public const string AssetNotCurrentlyAssignedWithId =
        "Asset with ID {0} is not currently assigned.";


    // Asset Request messages
    public const string AssetRequestCreatedSuccessfully =
        "Asset request created successfully.";

    public const string AssetRequestApprovedSuccessfully =
        "Asset request approved successfully.";

    public const string AssetRequestRejectedSuccessfully =
        "Asset request rejected successfully.";

    public const string AssetRequestNotFound =
        "Asset request not found.";

    public const string AssetRequestAlreadyApproved =
        "This request is already approved.";

    public const string RejectedRequestCannotBeApproved =
        "A rejected request cannot be approved.";

    public const string AssetRequestAlreadyRejected =
        "This request is already rejected.";

    public const string ApprovedRequestCannotBeRejected =
        "An approved request cannot be rejected.";


    // Exception messages
    public const string UnexpectedError =
        "An unexpected error occurred.";

    // Common messages
    public const string OperationFailed =
        "Operation failed.";

    public const string SomethingWentWrong =
        "Something went wrong.";
}
