using Bibliotheque.Domain;

namespace Bibliotheque.Test.Utilities
{
    internal class LivreFullDataEqualityComparer : IEqualityComparer<Livre>
    {
        private readonly bool _includeIsbnInComparison;

        public LivreFullDataEqualityComparer(bool includeIsbnInComparison = true)
        {
            _includeIsbnInComparison = includeIsbnInComparison;
        }

        public bool Equals(Livre? x, Livre? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null) return false;
            if (y is null) return false;
            if (x.GetType() != y.GetType()) return false;

            return (!_includeIsbnInComparison || x.ISBN13.Equals(y.ISBN13))
                   && x.Titre == y.Titre 
                   && x.Auteur == y.Auteur 
                   && x.DatePublication.Equals(y.DatePublication) 
                   && x.Résumé == y.Résumé 
                   && x.Genre.Equals(y.Genre);
        }

        public int GetHashCode(Livre obj) => HashCode.Combine(obj.ISBN13, obj.Titre, obj.Auteur, obj.DatePublication, obj.Résumé, obj.Genre);
    }
}
