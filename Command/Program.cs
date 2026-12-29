using Command.Commands;

namespace Command
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var robotController = new RobotController();
            var robot = new Robot();

            robotController.AddCommand(new MoveDownCommand(robot));
            robotController.AddCommand(new MoveRightCommand(robot));
            robotController.AddCommand(new MoveUpCommand(robot));
            robotController.AddCommand(new MoveLeftCommand(robot));
            robotController.RunAllCommands();
            robotController.UndoLast();
            robotController.UndoLast();
            robotController.UndoLast();
            robotController.UndoLast();


            Console.ReadLine();
        }
    }
}
