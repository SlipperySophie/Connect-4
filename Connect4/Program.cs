using System.Web;

namespace Connect4
{
    public static class Global 
    {
        public static int playerPlaying = 1;
    }
    class Column : Button
    {
        int[] tokens = new int[6]; 
        public Column() : base() 
        {
            this.Click += new System.EventHandler(this.Column_Click);
        }

        void Column_Click(object sender, EventArgs e)
        {
            switch (Global.playerPlaying)
            {
                case 1:
                    tokens = Functions.addColumn(1, tokens);
                    Global.playerPlaying = 2;
                    break;
                case 2:
                    tokens = Functions.addColumn(2, tokens);
                    Global.playerPlaying = 1;
                    break;

            }
            string temporary = "";
            foreach (int i in tokens)
            {
                temporary += i;
            }
            MessageBox.Show(temporary);
        }
    }
    static class Functions
    {
        public static int[] addColumn(int toAdd, int[] tokens)
        {
            for (int i = 0; i < 6; i++)
            {
                if (tokens[i] == 0)
                {
                    tokens[i] = toAdd;
                    return tokens;
                }
                
            }
            return tokens;
        }
        public static bool checkWin(List<Column> board)
        {
            foreach (Column col in board)
            {

            }
            return false;
        }
    }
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
            Application.Run(new Form1());
        }
    }
}