/*
кстати лол 90% проекта написал Claude и ChatGPT, Copilot Code
а я сижу блять на табуретке это всё пишу  , и мне за это платят, а они просто сидят и пишут код, и им за это не платят

MIT License

Copyright (c) 2026 CandyFoxOwO, Claude, ChatGPT, Copilot Code

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

using BepInEx;
using HarmonyLib;
using System;
using System.Linq;
using UnityEngine;

namespace ModMenu
{
    [BepInPlugin("com.modmenu.example", "My Mod Menu", "1.0.0")]

    public class Class1 : BaseUnityPlugin
    {
        private bool showMenu = false;

        private Rect windowRect = new Rect(100, 100, 300, 230);

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.RightShift))
            {
                showMenu = !showMenu;
                Debug.Log("try open menu");
            }
        }

        private void OnGUI()
        {
            if (!showMenu)
                return;

            windowRect = GUI.Window(
                123,
                windowRect,
                DrawWindow,
                "DENGI TELKI DOLARI"
            );
        }

        private string input1 = "";
        private string input2 = "";
        public static bool PLUGINGodMode = false;
        public static bool PLUGININFOXYGEN = false;
        private Harmony harmony;
        private void Awake()
        {
            harmony = new Harmony("example.godmode");
            harmony.PatchAll();

            Logger.LogInfo("GodMode loaded!");
        }

        private void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }

        private void DrawWindow(int windowID)
        {
            GUILayout.Space(10);

            GUILayout.Label("Mod Menu CW 1.0.0");

            GUILayout.Space(10);

            // Give money
            GUILayout.BeginHorizontal();

            input1 = GUILayout.TextField(input1);

            input1 = new string(input1.Where(char.IsDigit).ToArray());

            if (GUILayout.Button("give money", GUILayout.Width(120)))
            {
                if (int.TryParse(input1, out int amount))
                {
                    SurfaceNetworkHandler.RoomStats.AddMoney(amount);
                }
                else
                {
                    Logger.LogInfo("Enter a valid number!");
                }
            }

            GUILayout.EndHorizontal();

            // Give metacoins
            GUILayout.BeginHorizontal();

            input2 = GUILayout.TextField(input2);

            input2 = new string(input2.Where(char.IsDigit).ToArray());

            if (GUILayout.Button("give metacoins", GUILayout.Width(120)))
            {
                if (int.TryParse(input2, out int value))
                {
                    MetaProgressionHandler.AddMetaCoins(value);
                }
                else
                {
                    Logger.LogInfo("Enter a valid number!");
                }
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            if (GUILayout.Button(Class1.PLUGINGodMode ? "God mode ON" : "God mode OFF"))
            {
                Class1.PLUGINGodMode = !Class1.PLUGINGodMode;
            }

            if (GUILayout.Button(Class1.PLUGININFOXYGEN ? "Enable Using Oxygen" : "Disable Using Oxygen"))
            {
                Class1.PLUGININFOXYGEN = !Class1.PLUGININFOXYGEN;
            }

            GUILayout.Space(10);

            if (GUILayout.Button("close"))
            {
                showMenu = false;
            }
            GUILayout.Space(2);
            GUI.skin.label.fontSize = 10;
            GUILayout.Label("https://github.com/CandyFursona/Content-Warning-Patch");
            GUI.skin.label.fontSize = 14;
            GUI.DragWindow(new Rect(0, 0, 10000, 25));
        }
    }
}
