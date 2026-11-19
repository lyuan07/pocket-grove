using System;

namespace PocketGrove.UnityAdapter
{
    public static class PieceColorPalette
    {
        public static string GetHexColor(string pieceId)
        {
            switch (pieceId)
            {
                case "single":
                    return "#FFD166";
                case "domino-horizontal":
                    return "#FF7A7A";
                case "domino-vertical":
                    return "#FF9F43";
                case "tri-horizontal":
                    return "#F973C5";
                case "tri-vertical":
                    return "#A78BFA";
                case "square-2":
                    return "#F6D365";
                case "l-3":
                    return "#4D96FF";
                case "l-3-mirror":
                    return "#55C98A";
                case "line-4-horizontal":
                    return "#35C2D9";
                case "line-4-vertical":
                    return "#6772E5";
                case "t-4":
                    return "#A855F7";
                case "diagonal-down-right-2":
                    return "#2DD4BF";
                default:
                    throw new ArgumentOutOfRangeException(nameof(pieceId), pieceId, "No color is configured for this piece type.");
            }
        }
    }
}
