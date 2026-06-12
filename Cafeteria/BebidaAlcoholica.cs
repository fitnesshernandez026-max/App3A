using System;

namespace Calificaciones.Cafeteria
{
    internal class BebidaAlcoholica : Bebida
    {
        private int PorcentajeAlcohol;
        private string TipoAlcohol;

        public int porcentajeAlcohol
        {
            get { return PorcentajeAlcohol; }
            set { PorcentajeAlcohol = value; }
        }

        public string tipoAlcohol
        {
            get { return TipoAlcohol; }
            set { TipoAlcohol = value; }
        }

        public BebidaAlcoholica(string _nombre, string _tamaño, float _precio, int _porcentajeAlcohol, string _tipoAlcohol)
            : base(_nombre, _tamaño, _precio)
        {
            PorcentajeAlcohol = _porcentajeAlcohol;
            TipoAlcohol = _tipoAlcohol;
        }

        public override string Preparar()
        {
            return $"Preparando {Nombre} | Tamaño: {Tamaño} | {PorcentajeAlcohol}% Alcohol | Tipo: {TipoAlcohol}";
        }

        public string Mensaje()
        {
            return $"{Nombre} - Alcohólica";
        }
    }
}