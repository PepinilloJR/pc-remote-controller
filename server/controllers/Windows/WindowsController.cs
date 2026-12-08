using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using configuration;
using Controller;
using Controller;
using static Controller.Sys32;
namespace Controller
{
    public class WindowsController : IControllerBase
    {
        // windows API imports
        string lastInputClick;


        public WindowsController()
        {
            lastInputClick = "";
        }


        public string getType()
        {
            return "WindowsController";
        }

        public void WriteText(string input)
        {
            Sys32.INPUT ex = new Sys32.INPUT();
            Sys32.INPUT[] exampleInput = { ex };
            exampleInput[0].Type = 1;
            exampleInput[0].Data.Keyboard.Vk = 0;
            exampleInput[0].Data.Keyboard.Flags = 0x0004;
            exampleInput[0].Data.Keyboard.Scan = input.ToCharArray()[0]; // char can directly be converted to unicode 
            exampleInput[0].Data.Keyboard.ExtraInfo = IntPtr.Zero;
            exampleInput[0].Data.Keyboard.Time = 0;
            Console.WriteLine(input);
            Sys32.SendInput(1, exampleInput, Marshal.SizeOf(typeof(Sys32.INPUT)));

        }

        public void WriteTextSpecial(string input)
        {
            Sys32.INPUT ex = new Sys32.INPUT();
            Sys32.INPUT[] exampleInput = { ex };
            exampleInput[0].Type = 1;

            Enum.TryParse(input, true, out VirtualKeys vk);
            exampleInput[0].Data.Keyboard.Vk = ((char)vk);
            exampleInput[0].Data.Keyboard.Flags = 0;
            exampleInput[0].Data.Keyboard.Scan = 0; // char can directly be converted to unicode 
            exampleInput[0].Data.Keyboard.ExtraInfo = IntPtr.Zero;
            exampleInput[0].Data.Keyboard.Time = 0;
            Console.WriteLine(input);
            Sys32.SendInput(1, exampleInput, Marshal.SizeOf(typeof(Sys32.INPUT)));

        }


        public void ClickMouse(string button)
        {
            Sys32.GetCursorPos(out Sys32.POINT pt);


            if (button.Equals("left_click"))
            {
                Sys32.mouse_event(Sys32.MOUSEEVENTF_LEFTDOWN, (uint)pt.x, (uint)pt.y, 0, 0);

            }
            else if (button.Equals("right_click"))
            {
                Sys32.mouse_event(Sys32.MOUSEEVENTF_RIGHTDOWN, (uint)pt.x, (uint)pt.y, 0, 0);

            }
            else if (button.Equals("right_click_up") && !lastInputClick.Equals("right_click_up"))
            {
                Sys32.mouse_event(Sys32.MOUSEEVENTF_RIGHTUP, (uint)pt.x, (uint)pt.y, 0, 0);

            }
            else if (button.Equals("left_click_up") && !lastInputClick.Equals("left_click_up"))
            {
                Sys32.mouse_event(Sys32.MOUSEEVENTF_LEFTUP, (uint)pt.x, (uint)pt.y, 0, 0);

            }
            else if (button.Contains("wheel_up"))
            {
                Sys32.mouse_event(Sys32.MOUSEEVENTF_WHEEL, 0, 0, 50, 0);
            }
            else if (button.Contains("wheel_down"))
            {
                Sys32.mouse_event(Sys32.MOUSEEVENTF_WHEEL, 0, 0, (unchecked((uint)(-120))), 0);
            }

            lastInputClick = button;
        }

        public void VolumenChange(string vol_dir)
        {
            // this bifurcation is redundant 0.5f, but later on will make sense when direct volume control being implemented so idk :b
            if (vol_dir == "vol_up")
            {
                WriteTextSpecial(vol_dir);

            }
            else if (vol_dir == "vol_down")
            {
                WriteTextSpecial(vol_dir);
            }
        }

        public void JoyStickMoveMouse(string coordinates)
        {
            Sys32.GetCursorPos(out Sys32.POINT pt);
          
            float dx = float.Parse(coordinates.Split(":")[1], CultureInfo.InvariantCulture);
            float dy = float.Parse(coordinates.Split(":")[2], CultureInfo.InvariantCulture);

            float Xaceleration = Configuration.RemoteConfig.mouseacceleration;
            float Yaceleration = Configuration.RemoteConfig.mouseacceleration;

            int vx = (int)(dx * Xaceleration);
            int vy = (int)(dy * Yaceleration);

            Sys32.INPUT mouseInput = new Sys32.INPUT();
            Sys32.INPUT[] inputs = { mouseInput };
            inputs[0].Type = 0;

            inputs[0].Data.Mouse.X = vx;
            inputs[0].Data.Mouse.Y = vy;
            inputs[0].Data.Mouse.Flags = Sys32.MOUSEEVENTF_MOVE;
            inputs[0].Data.Mouse.MouseData = 0;
            inputs[0].Data.Mouse.Time = 0;
            inputs[0].Data.Mouse.ExtraInfo = IntPtr.Zero;
            
            Sys32.SendInput(1, inputs, Marshal.SizeOf(typeof(Sys32.INPUT)));

        }

    }


}
