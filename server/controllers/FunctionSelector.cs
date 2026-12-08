using configuration;

namespace Controller
{
    public class FunctionSelector
    {
        static long lastMessageTimeStamp = 0;

        public static string parseMessage(string crude)
        {
            string[] messages = crude.TrimEnd('\r', '\n', '\0').Split('|');
            string message = messages[messages.Length - 1].ToLower();
            message = message.Remove(message.Length - 1);
            Console.WriteLine("Received: " + message);
            if (message.Split("#").Length > 1)
            {
                long currentTimeStamp = long.Parse(message.Split("#")[1]);

                if (currentTimeStamp < lastMessageTimeStamp)
                {
                    return "Ignore";
                }

                lastMessageTimeStamp = currentTimeStamp;
                message = message.Split("#")[0];
            }

            return message;
        }

        public static void selectFunction(string message_, IControllerBase controller)
        {

            string message = parseMessage(message_);

            if (message.Length == 1)
            {
                controller.WriteText(message);
            }
            else if (message.Contains("special"))
            {
                message = message.Replace("special", "").ToLower();
                controller.WriteTextSpecial(message);
            }
            else if (message.Contains("vol"))
            {

                controller.VolumenChange(message);
            }
            else if (message.Contains("joystick"))
            {
                controller.JoyStickMoveMouse(message);
            }
            else if (message.Contains("configuration"))
            {
                Console.WriteLine("Configuracion nueva recibida: " + message);
                message = message.Replace("configuration:", "");
                ConfigLoader.changeConfigFile(message);
            }
            else if (message.Contains("Ignore"))
            {

            }
            else
            {
                controller.ClickMouse(message);
            }
        }
    }

}