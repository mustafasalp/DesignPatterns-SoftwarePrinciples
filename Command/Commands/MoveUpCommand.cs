using System;
using System.Collections.Generic;
using System.Text;

namespace Command.Commands
{
    public class MoveUpCommand : ICommand
    {
        private readonly Robot _robot;

        public MoveUpCommand(Robot robot)
        {
            _robot = robot;
        }

        public void Execute()
        {
            _robot.MoveUp();
        }

        public void Undo()
        {
            _robot.MoveDown();
        }
    }
}
