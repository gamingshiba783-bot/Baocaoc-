namespace Baibaocao.net
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
<<<<<<< HEAD
=======
            // Dang nhap truoc, dung thi moi mo form chinh
<<<<<<< HEAD
            //using (var login = new LoginForm())
            //{
            //    if (login.ShowDialog() != DialogResult.OK)
            //        return;
            //}
=======
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }
>>>>>>> e10a846015b7a431af065235c6e222b59c902e93
>>>>>>> 40f489e562fe1ea7be97998e89207a5223f7c5d4
            Application.Run(new Form1());
        }
    }
}