namespace SafeConverter.Generators.Internal;

/// <summary>
/// 枚举信息集合,值相等用于增量缓存比较
/// </summary>
internal sealed class EnumInfoCollection : IEquatable<EnumInfoCollection> {
    /// <summary>
    /// 枚举信息列表
    /// </summary>
    private readonly ImmutableArray<EnumInfo> _items;

    /// <summary>
    /// 初始化枚举信息集合
    /// </summary>
    public EnumInfoCollection( ImmutableArray<EnumInfo> items ) {
        _items = items;
    }

    /// <summary>
    /// 枚举信息列表
    /// </summary>
    public ImmutableArray<EnumInfo> Items => _items;

    /// <summary>
    /// 合并另一个集合,按全名去重并排序保证产物稳定
    /// </summary>
    public EnumInfoCollection Merge( EnumInfoCollection other ) {
        if( other == null || other._items.IsEmpty )
            return this;
        if( _items.IsEmpty )
            return other;
        var map = new Dictionary<string, EnumInfo>( StringComparer.Ordinal );
        foreach( var item in _items )
            map[item.FullName] = item;
        foreach( var item in other._items )
            map[item.FullName] = item;
        return new EnumInfoCollection( map.Values.OrderBy( t => t.FullName, StringComparer.Ordinal ).ToImmutableArray() );
    }

    /// <inheritdoc/>
    public bool Equals( EnumInfoCollection other ) {
        if( other == null )
            return false;
        if( ReferenceEquals( this, other ) )
            return true;
        if( _items.Length != other._items.Length )
            return false;
        for( var index = 0; index < _items.Length; index++ ) {
            if( _items[index] != other._items[index] )
                return false;
        }
        return true;
    }

    /// <inheritdoc/>
    public override bool Equals( object obj ) => Equals( obj as EnumInfoCollection );

    /// <summary>
    /// 按元素数量与首末元素哈希生成哈希码,混入内容避免同长度集合哈希碰撞
    /// </summary>
    public override int GetHashCode() {
        unchecked {
            var hash = _items.Length;
            if( _items.Length > 0 ) {
                hash = ( hash * 397 ) ^ _items[0].GetHashCode();
                hash = ( hash * 397 ) ^ _items[_items.Length - 1].GetHashCode();
            }
            return hash;
        }
    }
}
