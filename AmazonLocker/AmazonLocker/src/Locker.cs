using AmazonLocker.src;

namespace AmazonLocker;

public class Locker
{
    private readonly Compartment[] _compartments;

    private readonly RandomCodeGenerator _randomCodeGenerator;

    private readonly Dictionary<string, AccessToken> _accessTokenByCode;


    public Locker(Compartment[] compartments)
    {
        _compartments = compartments.ToArray();
        _accessTokenByCode = new Dictionary<string, AccessToken>();
        _randomCodeGenerator = new RandomCodeGenerator();
    }

    public Result TryDepositPackage(CompartmentSize size)
    {
        Compartment? compartment = GetAvailableCompartment(size);
        if (compartment == null)
            return Result.NoAvailableCompartment;

        AccessToken accessToken = GenerateAccessToken(compartment);

        compartment.MarkAsOccupied();

        _accessTokenByCode.Add(accessToken.GetCode(), accessToken);

        //notify user with accessTokenCode (sms, email, etc) - not implemented here (out of scope)

        compartment.Open();

        return Result.Success;
    }

    private AccessToken GenerateAccessToken(Compartment compartment)
    {
        string accessTokenCode;
        do
        {
            accessTokenCode = _randomCodeGenerator.Generate();
        } while (_accessTokenByCode.ContainsKey(accessTokenCode));

        return new AccessToken(accessTokenCode, compartment);
    }

    public Result TryPickup(string accessTokenCode)
    {
        if (string.IsNullOrEmpty(accessTokenCode))
            return Result.InvalidToken;

        if (!_accessTokenByCode.TryGetValue(accessTokenCode, out AccessToken? accessToken))
            return Result.InvalidToken;

        if(accessToken.IsExpired())
            return Result.TokenExpired;

        ClearDeposit(accessToken);

        return Result.Success;
    }


    public void ClearCompartmentsWithExpiredTokens()
    {
        foreach (var token in _accessTokenByCode.Values)
        {
            if(token.IsExpired())
            {
                ClearDeposit(token);
            }
        }
    }

    private Compartment? GetAvailableCompartment(CompartmentSize size)
    {
        return _compartments.FirstOrDefault(compartment => compartment.IsAvailable() 
            && compartment.GetSize() == size);
    }


    private void ClearDeposit(AccessToken accessToken)
    {
        var compartment = accessToken.GetCompartment();
        compartment.Open();
        compartment.MarkAsAvailable();
        _accessTokenByCode.Remove(accessToken.GetCode());
    }
}
