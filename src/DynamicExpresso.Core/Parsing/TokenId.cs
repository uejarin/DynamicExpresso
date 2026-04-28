namespace DynamicExpresso.Parsing
{
	internal enum TokenId
	{
		Unknown,
		End,
		/// <summary>
		/// 标识符
		/// </summary>
		Identifier,
		/// <summary>
		/// 字符常量
		/// </summary>
		CharLiteral,
		/// <summary>
		/// 字符串常量
		/// </summary>
		StringLiteral,
		/// <summary>
		/// 整型常量
		/// </summary>
		IntegerLiteral,
		/// <summary>
		/// 实数常量
		/// </summary>
		RealLiteral,
		/// <summary>
		/// 逻辑非  取反
		/// </summary>
		Exclamation,
		/// <summary>
		/// 百分比 取余
		/// </summary>
		Percent,
		/// <summary>
		/// 开括号 (
		/// </summary>
		OpenParen,
		/// <summary>
		/// )
		/// </summary>
		CloseParen,
		/// <summary>
		/// *
		/// </summary>
		Asterisk,
		/// <summary>
		/// +
		/// </summary>
		Plus,
		/// <summary>
		/// ,
		/// </summary>
		Comma,
		Minus,
		/// <summary>
		/// 按位取反
		/// </summary>
		Tilde,
		/// <summary>
		/// .
		/// </summary>
		Dot,
		/// <summary>
		///  ??
		/// </summary>
		QuestionQuestion,
		/// <summary>
		///  / 除号
		/// </summary>
		Slash,
		/// <summary>
		/// 冒号
		/// </summary>
		Colon,
		/// <summary>
		/// 小于等于
		/// </summary>
		LessThan,
		/// <summary>
		/// 大于等于
		/// </summary>
		GreaterThan,
		Question,
		/// <summary>
		/// 左方括号 [
		/// </summary>
		OpenBracket,
		/// <summary>
		/// 右方括号 ]
		/// </summary>
		CloseBracket,
		/// <summary>
		/// 不等于 !=
		/// </summary>
		ExclamationEqual,
		/// <summary>
		/// 按位与
		/// </summary>
		Amphersand,
		/// <summary>
		/// 逻辑 且
		/// </summary>
		DoubleAmphersand,
		/// <summary>
		/// 比较运算符 小于等于
		/// </summary>
		LessThanEqual,
		/// <summary>
		/// 比较运算符 等于
		/// </summary>
		DoubleEqual,
		/// <summary>
		/// 比较运算符 大于等于
		/// </summary>
		GreaterThanEqual,
		/// <summary>
		/// 按位或(|)
		/// </summary>
		Bar,
		/// <summary>
		/// 逻辑或(||)
		/// </summary>
		DoubleBar,
		/// <summary>
		/// =
		/// </summary>
		Equal,
		/// <summary>
		/// ^ 
		/// </summary>
		Caret,
		/// <summary>
		/// {
		/// </summary>
		OpenCurlyBracket,
		/// <summary>
		/// }
		/// </summary>
		CloseCurlyBracket,
		/// <summary>
		/// ->
		/// </summary>
		LambdaArrow,
	}

}
