/*--------------------------------------------------------------------------------------------
 *  Copyright (c) Microsoft Corporation. All rights reserved.
 *  Licensed under the MIT License. See LICENSE in the project root for license information.
 *-------------------------------------------------------------------------------------------*/

using System.Threading.Tasks;
using Xunit;

namespace Microsoft.Unity.Analyzers.Tests;

public class PhysicsAllocMethodUsageTests : BaseDiagnosticVerifierTest<PhysicsAllocMethodUsageAnalyzer>
{
	[Fact]
	public Task TestRaycastAll()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update() {
        var result = Physics.RaycastAll(Vector3.zero, Vector3.zero);
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(7, 30)
			.WithMessage("Compared to 'RaycastAll', 'RaycastNonAlloc' is not allocating memory.");

		return VerifyCSharpDiagnosticAsync(test, diagnostic);
	}

	[Fact]
	public Task TestOverlapBox()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update() {
        var result = Physics.OverlapBox(Vector3.zero, Vector3.zero);
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(7, 30)
			.WithMessage("Compared to 'OverlapBox', 'OverlapBoxNonAlloc' is not allocating memory.");

		return VerifyCSharpDiagnosticAsync(test, diagnostic);
	}

	[Fact]
	public Task TestOverlapBoxNonAlloc()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update() {
		var results = new Collider[3];
        Physics.OverlapBoxNonAlloc(Vector3.zero, Vector3.zero, results);
    }
}
";

		return VerifyCSharpDiagnosticAsync(test);
	}
}
