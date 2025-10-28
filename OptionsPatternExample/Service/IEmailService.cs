namespace OptionsPatternExample.Service
{
    public interface IEmailService
    {        
        public void SendEmail(string to,string subject, string body);
    }
}
