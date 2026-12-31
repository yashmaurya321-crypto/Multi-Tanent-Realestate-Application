namespace backend.Auth;

public enum Resource { Properties, Customers, Leads, Visits, Deals, Payments, Team, Agency, Billing }
public enum Act { Read, Write, Delete }

public static class Permissions
{
    public const string Owner = "owner", Admin = "admin", Broker = "broker", Employee = "employee";

    private static readonly string[] All = [Owner, Admin, Broker, Employee];
    private static readonly string[] Managers = [Owner, Admin];
    private static readonly string[] Staff = [Owner, Admin, Employee];

    private static readonly Dictionary<(Resource, Act), string[]> Matrix = new()
    {
        [(Resource.Properties, Act.Read)] = All,
        [(Resource.Properties, Act.Write)] = Staff,
        [(Resource.Properties, Act.Delete)] = Managers,
        [(Resource.Customers, Act.Read)] = All,
        [(Resource.Customers, Act.Write)] = All,
        [(Resource.Customers, Act.Delete)] = Managers,
        [(Resource.Leads, Act.Read)] = All,
        [(Resource.Leads, Act.Write)] = All,
        [(Resource.Leads, Act.Delete)] = Managers,
        [(Resource.Visits, Act.Read)] = All,
        [(Resource.Visits, Act.Write)] = All,
        [(Resource.Visits, Act.Delete)] = Managers,
        [(Resource.Deals, Act.Read)] = [Owner, Admin, Broker],
        [(Resource.Deals, Act.Write)] = Managers,
        [(Resource.Deals, Act.Delete)] = Managers,
        [(Resource.Payments, Act.Read)] = Managers,
        [(Resource.Payments, Act.Write)] = Managers,
        [(Resource.Payments, Act.Delete)] = Managers,
        [(Resource.Team, Act.Read)] = Staff,
        [(Resource.Team, Act.Write)] = Managers,
        [(Resource.Agency, Act.Write)] = Managers,
        [(Resource.Billing, Act.Read)] = [Owner],
        [(Resource.Billing, Act.Write)] = [Owner],
    };

    public static bool Allows(string role, Resource resource, Act act) =>
        Matrix.TryGetValue((resource, act), out var roles) && roles.Contains(role);

    public static string[] For(string role) =>
        [.. Matrix.Where(x => x.Value.Contains(role))
            .Select(x => $"{x.Key.Item1}.{x.Key.Item2}".ToLowerInvariant())];

    public static bool CanAssign(string role) => role is Owner or Admin or Employee;

    public static bool CanManage(string actor, string target) =>
        (actor == Owner && target is Admin or Broker or Employee)
        || (actor == Admin && target is Broker or Employee);
}
