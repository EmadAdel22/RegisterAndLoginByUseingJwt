using loginRegisterJWT.models;

namespace loginRegisterJWT.Services
{
    public interface IAuthServic
    {

        
        Task<AuthMOdel> RegisterAsync(registerModel model);
        Task<AuthMOdel> GetTokenAsync(tokenREquestModel model);

    }
}
