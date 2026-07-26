using ProjectAvarice;
using System.IO;

Game game = new Game();

string projectFolder  =
    Directory.GetParent(AppContext.BaseDirectory)!
             .Parent!
             .Parent!
             .Parent!
             .FullName;

if (DeveloperTools.Run(projectFolder))
{
    return;
}

game.Start();

//ParserTester tester = new ParserTester();

//tester.Run();

//ProjectDumper.Dump(
//    Directory.GetParent(AppContext.BaseDirectory)!
//             .Parent!
//             .Parent!
//             .Parent!
//             .FullName);

