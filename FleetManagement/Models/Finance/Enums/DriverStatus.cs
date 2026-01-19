namespace FleetManagement.Models.Finance.Enums
{
    public enum DriverStatus
    {
        Available = 0,  // Added - Driver is free and ready for assignments
        Active = 1,     // Driver is currently on a trip
        InActive = 2,   // Driver is not working
        Suspended = 3,  // Driver account suspended
        OnLeave = 4     // Driver is on leave
    }
}
