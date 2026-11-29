using FlappyBird.Forms;

namespace FlappyBird;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new OyunForm());
    }
}
