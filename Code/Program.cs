/*
    Mace
    Copyright (C) 2011-2012 Robson
    http://iceyboard.no-ip.org

    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program.  If not, see <http://www.gnu.org/licenses/>.
*/

/* Useful links
   ------------

 * Project site
    * http://code.google.com/p/mace-minecraft/
 * To Do
    * http://code.google.com/p/mace-minecraft/wiki/ToDo
 * Block IDs
    * http://www.minecraftwiki.net/wiki/File:DataValuesBeta.png
 * Data values
    * http://www.minecraftwiki.net/wiki/Data_values
 * Substrate site
    * http://code.google.com/p/substrate-minecraft/
 * Substrate topic
    * http://www.minecraftforum.net/topic/245996-sdk-substrate-map-editing-library-for-cnet-051/
 
 */

using System;
using System.Collections.Generic;
using System.IO;
using Substrate;
using System.Windows.Forms;

namespace Mace
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            // Resource paths in the original generator are relative to its
            // installation, not to the shell or desktop shortcut directory.
            Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
            bool smokeTest = Array.IndexOf(args, "--smoke-test") >= 0;
            if (smokeTest)
            {
                foreach (string path in new[] { "Resources/mace.png", "Resources/npc.jpg",
                    "Resources/about.jpg", "Resources/Splash.txt", "Resources/Mace/level.dat",
                    "Resources/Buildings/City.xml", "Resources/Themes/Medieval Buildings.xml" })
                    if (!File.Exists(path)) throw new FileNotFoundException("Missing MACE resource", path);
                var world = AnvilWorld.Open(Path.Combine("Resources", "Mace"));
                if (world == null || world.GetChunkManager() == null || world.GetBlockManager() == null)
                    throw new InvalidOperationException("Bundled Anvil template could not be opened.");
            }
            if (smokeTest) Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var main = new frmMace())
            {
                if (smokeTest)
                    main.Shown += (sender, e) => main.BeginInvoke(new Action(main.Close));
                Application.Run(main);
            }
            return 0;
        }
    }
}
