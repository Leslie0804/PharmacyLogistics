using PharmacyLogistics.Domain;

namespace PharmacyLogistics.UI
{
    /// <summary>Datos del clic sobre un nodo del mapa: qué nodo y con qué botón del mouse.</summary>
    public sealed class NodeClickedEventArgs : EventArgs
    {
        public NodeClickedEventArgs(DistributionNode node, MouseButtons button)
        {
            Node = node;
            Button = button;
        }

        public DistributionNode Node { get; }

        public MouseButtons Button { get; }
    }
}
