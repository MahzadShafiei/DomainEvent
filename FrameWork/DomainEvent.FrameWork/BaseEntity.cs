namespace DomainEvent.FrameWork
{
    public class BaseEntity: IEquatable<BaseEntity>
    {
        public long Id { get; set; }

        public bool Equals(BaseEntity? other) => this == other;

        public override bool Equals(object? obj)
        {
            return (obj is BaseEntity otherObject) && this.Id == otherObject.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator == (BaseEntity? left, BaseEntity? right)
        {
            if(left == null) return right == null;
            if(right == null || left == null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(BaseEntity? left, BaseEntity? right)
        {
            return !(left == right);
        }
    }
}
