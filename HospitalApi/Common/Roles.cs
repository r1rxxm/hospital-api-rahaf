using HospitalApi.Models;

namespace HospitalApi.Common;

public static class Roles
{
    public const string Admin = nameof(UserRole.Admin);
    public const string Receptionist = nameof(UserRole.Receptionist);
    public const string Doctor = nameof(UserRole.Doctor);

    // A comma means OR: "Admin,Receptionist" = either of them.
    public const string AdminOrReceptionist = Admin + "," + Receptionist;
    public const string AdminOrDoctor = Admin + "," + Doctor;
}