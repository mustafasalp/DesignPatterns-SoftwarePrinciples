using System;
using System.Collections.Generic;
using System.Text;

namespace Command.Commands
{
    public class MoveDownCommand : ICommand
    {
        private readonly Robot _robot;

        public MoveDownCommand(Robot robot)
        {
            _robot = robot;
        }

        public void Execute()
        {
            _robot.MoveDown();
        }

        public void Undo()
        {
            _robot.MoveUp();
        }
    }
}
