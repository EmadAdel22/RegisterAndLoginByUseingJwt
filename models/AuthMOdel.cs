namespace loginRegisterJWT.models
{
    public class AuthMOdel
    {
        public string message { get; set; }

        public bool isAuth { get; set; }

        public string username { get; set; }

        public string email { get; set; }

        public List<string> roles { get; set; }

        public string token { get; set; }

        public DateTime expiration { get; set; }
    }
}
