/*--------------------------------------------------------------------------------------------
 *  Copyright (c) Microsoft Corporation. All rights reserved.
 *  Licensed under the MIT License. See LICENSE in the project root for license information.
 *-------------------------------------------------------------------------------------------*/

using System.Threading.Tasks;
using Xunit;

namespace Microsoft.Unity.Analyzers.Tests;

public class ImplicitUsageAttributeSuppressorTests : BaseSuppressorVerifierTest<ImplicitUsageAttributeSuppressor>
{
	[Fact]
	public Task PrivateFieldWithCreateAttributeUnusedSuppressed()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    [Unity.Properties.CreateProperty]
    string someField = ""default"";
}
";
		var context = AnalyzerVerificationContext.Default
			.WithAnalyzerOption("dotnet_style_readonly_field", "false");

		var suppressor = ExpectSuppressor(ImplicitUsageAttributeSuppressor.Rule)
			.WithLocation(7, 12);

		return VerifyCSharpDiagnosticAsync(context, test, suppressor);
	}

	[Fact]
	public Task UnityPreserveTest()
	{
		const string test = @"
using UnityEngine;
using UnityEngine.Scripting;

class Camera : MonoBehaviour
{
    [Preserve]
    private void Foo() {
    }
}
";

		var suppressor = ExpectSuppressor(ImplicitUsageAttributeSuppressor.Rule)
			.WithLocation(8, 18);

		return VerifyCSharpDiagnosticAsync(test, suppressor);
	}

	[Fact]
	public Task OwnPreserveTest()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    [My.Own.Stuff.Preserve]
    private void Foo() {
    }
}

namespace My.Own.Stuff {
    public class PreserveAttribute : System.Attribute { }
}
";

		var suppressor = ExpectSuppressor(ImplicitUsageAttributeSuppressor.Rule)
			.WithLocation(7, 18);

		return VerifyCSharpDiagnosticAsync(test, suppressor);
	}

	[Fact]
	public Task UsedImplicitlyTest()
	{
		const string test = @"
using UnityEngine;
using JetBrains.Annotations;

class Camera : MonoBehaviour
{
    [UsedImplicitly]
    private void Foo() {
    }
}
";

		var suppressor = ExpectSuppressor(ImplicitUsageAttributeSuppressor.Rule)
			.WithLocation(8, 18);

		return VerifyCSharpDiagnosticAsync(test, suppressor);
	}
}
