using System;
using System.Collections.Generic;
using System.Text;

namespace Command.Commands
{
    public class MoveRightCommand : ICommand
    {
        private readonly Robot _robot;

        public MoveRightCommand(Robot robot)
        {
            _robot = robot;
        }

        public void Execute()
        {
            _robot.MoveRight();
        }

        public void Undo()
        {
            _robot.MoveLeft();
        }
    }
}
