namespace Appweb2.Models
{
    public class Login
    {
        public string Correo { get; set; }
        public string Password { get; set; }   // ← CORREGIDO: era byte[], el form manda string
    }
}
