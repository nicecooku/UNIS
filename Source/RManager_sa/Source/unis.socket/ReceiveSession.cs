
namespace unis.socket
{
    public class ReceiveSession
    {
        public ReceiveSession(SessionType type, int buffer_size)
        {
            Type = type;
            Buffer = new byte[buffer_size];
            ReceiveSize = 0;
        }

        public SessionType Type;
        public byte[] Buffer;
        public int ReceiveSize;
    }

    public enum SessionType
    {
        Size,		// 데이터를 보내기 전에 크기를 먼저 보낸다.
        Data		// 데이터를 보낸다.
    }
}
