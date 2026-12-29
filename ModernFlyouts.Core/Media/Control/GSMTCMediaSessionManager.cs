using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using Windows.Media.Control;

namespace ModernFlyouts.Core.Media.Control
{
    [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763.0")]
    public class GSMTCMediaSessionManager : MediaSessionManager
    {
        private GlobalSystemMediaTransportControlsSessionManager manager;
        private int generation;

        public override async void OnEnabled()
        {
            int request = ++generation;
            try
            {
                var result = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
                if (request != generation)
                    return;

                manager = result;
                manager.SessionsChanged += SessionsChanged;
                manager.CurrentSessionChanged += CurrentChanged;
                RefreshSessions();
            }
            catch (Exception ex) when (ex is COMException or UnauthorizedAccessException or InvalidOperationException or NotSupportedException)
            {
                // Volume controls remain available if Windows denies media access.
            }
        }

        private void SessionsChanged(GlobalSystemMediaTransportControlsSessionManager sender, SessionsChangedEventArgs args)
        {
            Application.Current?.Dispatcher.InvokeAsync(RefreshSessions);
        }

        private void CurrentChanged(GlobalSystemMediaTransportControlsSessionManager sender, CurrentSessionChangedEventArgs args)
        {
            Application.Current?.Dispatcher.InvokeAsync(UpdateCurrent);
        }

        private void UpdateCurrent()
        {
            if (manager == null)
                return;

            try
            {
                var current = manager.GetCurrentSession();
                var matches = MediaSessions.Cast<GSMTCMediaSession>()
                    .Where(s => s.Session.SourceAppUserModelId == current?.SourceAppUserModelId)
                    .ToArray();

                // Windows can return different WinRT objects for the same session.
                // An app ID is ambiguous when two browser windows share a player.
                var selected = current == null
                    ? MediaSessions.FirstOrDefault(s => s.IsPlaying) ?? MediaSessions.FirstOrDefault()
                    : matches.Length == 1 ? matches[0] : new GSMTCMediaSession(current);

                if (CurrentMediaSession != null && !MediaSessions.Contains(CurrentMediaSession))
                    CurrentMediaSession.Disconnect();

                foreach (var session in MediaSessions)
                    session.IsCurrent = session == selected;
                CurrentMediaSession = selected;
            }
            catch (COMException)
            {
                // A disappearing session will be removed by SessionsChanged.
            }
        }

        private void ClearSessions()
        {
            if (CurrentMediaSession != null && !MediaSessions.Contains(CurrentMediaSession))
                CurrentMediaSession.Disconnect();
            CurrentMediaSession = null;
            foreach (var session in MediaSessions)
                session.Disconnect();
            MediaSessions.Clear();
        }

        private void RefreshSessions()
        {
            if (manager == null)
                return;

            var snapshot = new List<GSMTCMediaSession>();
            try
            {
                foreach (var session in manager.GetSessions())
                    snapshot.Add(new GSMTCMediaSession(session));
            }
            catch (COMException)
            {
                foreach (var session in snapshot)
                    session.Disconnect();
                return;
            }

            ClearSessions();
            foreach (var session in snapshot)
                MediaSessions.Add(session);
            UpdateCurrent();
            RaiseMediaSessionsChanged();
        }

        public override void OnDisabled()
        {
            ++generation;
            if (manager != null)
            {
                manager.SessionsChanged -= SessionsChanged;
                manager.CurrentSessionChanged -= CurrentChanged;
                manager = null;
            }

            ClearSessions();
            RaiseMediaSessionsChanged();
        }
    }
}
