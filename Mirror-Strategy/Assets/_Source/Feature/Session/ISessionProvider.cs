using System.Collections.Generic;

namespace Feature.Session
{
    public interface ISessionProvider
    {
        IReadOnlyList<PlayerSession> GetAllSessions();
    }
}
