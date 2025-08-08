namespace Domain.ValueObjects;

public class Uuid
{
    public string Id { get; private set; }

    public string Company { get; private set; }

    public string Context { get; private set; }

    public Uuid(string company, string uuid)
    {
        if (!IsValid(uuid)) {
            throw new ArgumentException("The argument Uuid is not a valid");
        }

        this.Id = uuid.Split('#').Last();
        this.Context = uuid.Split('#').First();
        this.Company = company.Split('#').Last();
    }
    public static Uuid Factory(string pk)
    {
        return new Uuid(pk.Split('.').First(), pk.Split('.').Last());
    }

    public static Uuid Factory(string company, string uuid)
    {
        return new Uuid(company, uuid);
    }

    public static Uuid Factory(string company, string context, string uuid)
    {
        return new Uuid(company, string.Format("{0}#{1}", context, uuid));
    }

    private static bool IsValid(string uuid)
    {
        return uuid.Contains('#') && Guid.TryParse(uuid.Split('#').Last(), out _);
    }

    public override string ToString()
    {
        return string.Format("company#{0}.{1}#{2}", this.Company, this.Context, this.Id);
    }
}
