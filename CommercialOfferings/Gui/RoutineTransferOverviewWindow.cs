using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace CommercialOfferings.Gui
{
    class RoutineTransferOverviewWindow : WindowBase
    {
        RoutineControl _routineControl = null;

        private Vector2 scrollPosition;

        public List<RoutineTransferMission> RoutineTransferMissions = null;

        public RoutineTransferOverviewWindow(RoutineControl routineControl) : base("Transfer Missions", new Rect(), 300, 60)
        {
            _routineControl = routineControl;
        }

        public override void WindowUpdate()
        {

        }

        public override void WindowUI()
        {
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true, GUILayout.Width(300), GUILayout.Height(200));
            if (RoutineTransferMissions != null && RoutineTransferMissions.Count > 0)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label("Mission Name", RmmStyle.Instance.LabelStyle, GUILayout.Width(140));
                GUILayout.Label("Docking Port", RmmStyle.Instance.LabelStyle, GUILayout.Width(90));
                GUILayout.EndHorizontal();
                foreach (RoutineTransferMission routineTransferMission in RoutineTransferMissions)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(routineTransferMission.Name, RmmStyle.Instance.LabelStyle, GUILayout.Width(140));
                    GUILayout.Label(RmmScenario.Instance.GetRegisteredDockingPort(routineTransferMission.flightIdDepartureDockPart), RmmStyle.Instance.LabelStyle, GUILayout.Width(90));
                    if (GUILayout.Button(">", RmmStyle.Instance.ButtonStyle, GUILayout.Width(20), GUILayout.Height(20)))
                    {
                        _routineControl.RoutineTransferDetail(routineTransferMission.MissionId, routineTransferMission.flightIdDepartureDockPart, this);
                    }
                    GUILayout.EndHorizontal();
                }
            }
            GUILayout.EndScrollView();
        }
    }
}
