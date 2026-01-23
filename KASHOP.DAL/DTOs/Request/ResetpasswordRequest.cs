namespace KASHOP.DAL
{
    public class ResetpasswordRequest
    {
        public string Code { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}