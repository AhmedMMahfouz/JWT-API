namespace JWTAuthentication.DTO
{
    public class RegistrationResultDTO
    {
        public bool IsSuccess { get; set; }
        public IEnumerable<string> Errors { get; set; }
         

    }
}
