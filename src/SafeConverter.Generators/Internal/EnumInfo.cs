namespace SafeConverter.Generators.Internal;

/// <summary>
/// 枚举信息,值相等用于增量缓存比较
/// </summary>
internal sealed record EnumInfo( string FullName, string AssemblyName, string UnderlyingType, ImmutableArray<EnumMember> Members ) {
    /// <summary>
    /// 按全名、底层类型与逐成员内容判定相等
    /// </summary>
    public bool Equals( EnumInfo other ) {
        if( other == null )
            return false;
        if( ReferenceEquals( this, other ) )
            return true;
        if( FullName != other.FullName || UnderlyingType != other.UnderlyingType )
            return false;
        if( Members.Length != other.Members.Length )
            return false;
        for( var index = 0; index < Members.Length; index++ ) {
            if( Members[index] != other.Members[index] )
                return false;
        }
        return true;
    }

    /// <summary>
    /// 按全名、底层类型与成员数量生成哈希码
    /// </summary>
    public override int GetHashCode() {
        unchecked {
            var hash = FullName != null ? FullName.GetHashCode() : 0;
            hash = ( hash * 397 ) ^ ( UnderlyingType != null ? UnderlyingType.GetHashCode() : 0 );
            hash = ( hash * 397 ) ^ Members.Length;
            return hash;
        }
    }
}
