using Microsoft.Xna.Framework;

namespace Casirraria.Content.Machines
{
    /// <summary> Where things are drawn on the frame picture, in pixels from its top left corner. </summary>
    /// <param name="ColumnX">Center of every reel.</param>
    /// <param name="RowY">Center of every row.</param>
    public sealed record SlotMachineLayout(
        Point Size, int[] ColumnX, int[] RowY, Point Cell, float SymbolScale, Point SpinButton, Point CloseButton)
    {
        public static readonly SlotMachineLayout Themed = new(
            new Point(650, 400), new[] { 88, 181, 278, 373, 467, 560 }, new[] { 85, 170, 255 },
            new Point(76, 78), 2f, new Point(212, 308), new Point(600, 10));

        public static readonly SlotMachineLayout Fruit = new(
            new Point(600, 369), new[] { 184, 242, 300, 358, 416 }, new[] { 123, 179, 235 },
            new Point(46, 54), 1.5f, new Point(230, 296), new Point(462, 48));
    }
}
