/*
    Copyright (C) 2014-2019 de4dot@gmail.com

    This file is part of dnSpy

    dnSpy is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    dnSpy is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with dnSpy.  If not, see <http://www.gnu.org/licenses/>.
*/

using System;
using System.ComponentModel.Composition;

namespace dnSpy.Contracts.Debugger.Breakpoints.Code {
	/// <summary>
	/// Evaluates a breakpoint condition and decides whether execution should pause.
	/// Use <see cref="ExportDbgCodeBreakpointConditionEvaluatorAttribute"/> to export an instance.
	/// </summary>
	public abstract class DbgCodeBreakpointConditionEvaluator {
		/// <summary>
		/// Tries to evaluate <paramref name="condition"/> for the current breakpoint hit.
		/// Return true if this evaluator handled the condition and wrote the evaluation result to
		/// <paramref name="shouldBreak"/> or <paramref name="errorMessage"/>.
		/// Return false to let another evaluator try.
		/// </summary>
		public abstract bool TryEvaluate(DbgBoundCodeBreakpoint boundBreakpoint, DbgThread thread, DbgCodeBreakpointCondition condition, out bool shouldBreak, out string? errorMessage);
	}

	/// <summary>Metadata</summary>
	public interface IDbgCodeBreakpointConditionEvaluatorMetadata {
		/// <summary>See <see cref="ExportDbgCodeBreakpointConditionEvaluatorAttribute.Order"/></summary>
		double Order { get; }
	}

	/// <summary>
	/// Exports a <see cref="DbgCodeBreakpointConditionEvaluator"/> instance.
	/// </summary>
	[MetadataAttribute, AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class ExportDbgCodeBreakpointConditionEvaluatorAttribute : ExportAttribute, IDbgCodeBreakpointConditionEvaluatorMetadata {
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="order">Order</param>
		public ExportDbgCodeBreakpointConditionEvaluatorAttribute(double order = double.MaxValue)
			: base(typeof(DbgCodeBreakpointConditionEvaluator)) => Order = order;

		/// <summary>
		/// Order
		/// </summary>
		public double Order { get; }
	}
}
