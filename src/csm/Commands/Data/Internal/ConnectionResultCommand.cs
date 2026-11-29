using System.Collections.Generic;
using CSM.API.Commands;
using ProtoBuf;

namespace CSM.Commands.Data.Internal
{
    /// <summary>
    ///     Returned from the server after the server receives
    ///     the connection request command. Contains if the server
    ///     accepts the connection or not (wrong password, incorrect mods,
    ///     different game version etc.)
    /// </summary>
    [ProtoContract]
    public class ConnectionResultCommand : CommandBase
    {
        /// <summary>
        ///     If the server accepts the connection
        /// </summary>
        [ProtoMember(1)]
        public bool Success { get; set; }

        /// <summary>
        ///     If success is false, this will contain a reason why
        ///     the server rejected the request.
        /// </summary>
        [ProtoMember(2)]
        public string Reason { get; set; }

        /// <summary>
        ///     The assigned client id if the connection
        ///     request was successful.
        /// </summary>
        [ProtoMember(3)]
        public int ClientId { get; set; }

        /// <summary>
        ///     Contains the Expansion DLC bit mask of the server for comparison,
        ///     when DLCs of the client and server don't match.
        /// </summary>
        [ProtoIgnore]
        public SteamHelper.ExpansionBitMask ExpansionBitMask { get; set; }

        // Serialize the full mask as an integer, not through the enum serializer.
        [ProtoMember(4)]
        public ulong ExpansionBitMaskWire
        {
            get { return unchecked((ulong)ExpansionBitMask); }
            set { ExpansionBitMask = unchecked((SteamHelper.ExpansionBitMask)value); }
        }

        /// <summary>
        ///     Contains the Modder Pack DLC bit mask of the server for comparison,
        ///     when DLCs of the client and server don't match.
        /// </summary>
        [ProtoIgnore]
        public SteamHelper.ModderPackBitMask ModderPackBitMask { get; set; }

        // Serialize the full mask as an integer, not through the enum serializer.
        [ProtoMember(5)]
        public ulong ModderPackBitMaskWire
        {
            get { return unchecked((ulong)ModderPackBitMask); }
            set { ModderPackBitMask = unchecked((SteamHelper.ModderPackBitMask)value); }
        }

        /// <summary>
        ///     Contains the list of loaded mod connections for comparison,
        ///     when mods of the client and server don't match.
        /// </summary>
        [ProtoMember(6)]
        public List<string> Mods { get; set; }

        /// <summary>
        ///     The current server's token. Can be used by the client
        ///     to provide information to the Steam Overlay.
        /// </summary>
        [ProtoMember(7)]
        public string ServerToken { get; set; }
    }
}
