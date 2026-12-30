using Python.Runtime;
using OasisReborn.Core;
using OasisReborn.Plugins.Python.Runtime;

namespace OasisReborn.Plugins.Python.API.Core
{
    public class GameAPI : IPythonPlugin
    {
        private PythonContext _context;

        /// <summary>
        /// Unique module name of the plugin.
        /// </summary>
        public string ModuleName => "game";

        public void Init(PythonContext context) => _context = context;

        public PyList get_item_by_id(uint id)
        {
            using (Py.GIL())
            {
                var result = new PyList();
                if (_context.Session.Player == null)
                    return result;

                var item = _context.Session.ReferenceManager.GetRefItem(id);

                if (item == null)
                    return result;

                var pyItem = PythonData.Dict(
                    ("Name", item.GetRealName()),
                    ("Servername", item.CodeName),
                    ("Id", item.ID),
                    ("Rarity", item.GetRarityName()),
                    ("Degree", item.Degree),
                    ("MaxStack", item.MaxStack),
                    ("ReqGender", item.ReqGender),
                    ("Country", item.Country.ToString()),
                    ("ReqLevel", item.ReqLevel1)
                );
                result.Append(pyItem);

                return result;
            }
        }

        public PyList get_item_by_str(string name)
        {
            using (Py.GIL())
            {
                var result = new PyList();
                if (_context.Session.Player == null)
                    return result;

                var item = _context.Session.ReferenceManager.GetRefItem(name);

                if (item == null)
                    return result;

                var pyItem = PythonData.Dict(
                    ("Name", item.GetRealName()),
                    ("Servername", item.CodeName),
                    ("Id", item.ID),
                    ("Rarity", item.GetRarityName()),
                    ("Degree", item.Degree),
                    ("MaxStack", item.MaxStack),
                    ("ReqGender", item.ReqGender),
                    ("Country", item.Country.ToString()),
                    ("ReqLevel", item.ReqLevel1)
                );
                result.Append(pyItem);

                return result;
            }
        }

        public PyList get_monster_by_id(uint id)
        {
            using (Py.GIL())
            {
                var result = new PyList();
                if (_context.Session.Player == null)
                    return result;

                var monster = _context.Session.ReferenceManager.GetRefObjChar(id);

                if (monster == null)
                    return result;

                var pyItem = PythonData.Dict(
                    ("Name", monster.GetRealName()),
                    ("Servername", monster.CodeName),
                    ("Id", monster.ID),
                    ("Rarity", monster.Rarity.ToString()),
                    ("Level", monster.Level),
                    ("Hp", monster.MaxHealth)
                );
                result.Append(pyItem);

                return result;
            }
        }

        public PyList get_monster_by_str(string name)
        {
            using (Py.GIL())
            {
                var result = new PyList();
                if (_context.Session.Player == null)
                    return result;

                var monster = _context.Session.ReferenceManager.GetRefObjChar(name);

                if (monster == null)
                    return result;

                var pyItem = PythonData.Dict(
                    ("Name", monster.GetRealName()),
                    ("Servername", monster.CodeName),
                    ("Id", monster.ID),
                    ("Rarity", monster.Rarity.ToString()),
                    ("Level", monster.Level),
                    ("Hp", monster.MaxHealth)
                );
                result.Append(pyItem);

                return result;
            }
        }
    }
}
