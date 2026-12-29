using System;
using System.Collections.Generic;
using System.Text;

namespace Command.Commands
{
    public class MoveLeftCommand : ICommand
    {
        private readonly Robot _robot;

        public MoveLeftCommand(Robot robot)
        {
            _robot = robot;
        }

        public void Execute()
        {
            _robot.MoveLeft();
        }

        public void Undo()
        {
            _robot.MoveRight();
        }
    }
}
