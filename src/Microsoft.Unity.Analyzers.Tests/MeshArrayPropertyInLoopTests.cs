/*--------------------------------------------------------------------------------------------
 *  Copyright (c) Microsoft Corporation. All rights reserved.
 *  Licensed under the MIT License. See LICENSE in the project root for license information.
 *-------------------------------------------------------------------------------------------*/

using System.Threading.Tasks;
using Xunit;

namespace Microsoft.Unity.Analyzers.Tests;

public class MeshArrayPropertyInLoopTests : BaseCodeFixVerifierTest<MeshArrayPropertyInLoopAnalyzer, MeshArrayPropertyInLoopCodeFix>
{
	[Fact]
	public async Task VerticesInForLoopCondition()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < mesh.vertices.Length; i++)
        {
            // some work
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(9, 29)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] meshVertices = mesh.vertices;
        for (int i = 0; i < meshVertices.Length; i++)
        {
            // some work
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task VerticesInForLoopConditionNoVariable()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        for (int i = 0; i < GetComponent<MeshFilter>().mesh.vertices.Length; i++)
        {
            // some work
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(8, 29)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Vector3[] meshVertices = GetComponent<MeshFilter>().mesh.vertices;
        for (int i = 0; i < meshVertices.Length; i++)
        {
            // some work
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}


	[Fact]
	public async Task VerticesInForLoopBody()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < 10; i++)
        {
            var v = mesh.vertices[i];
            var x = mesh.vertices[i] + mesh.vertices[i];
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(11, 21)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] meshVertices = mesh.vertices;
        for (int i = 0; i < 10; i++)
        {
            var v = meshVertices[i];
            var x = meshVertices[i] + meshVertices[i];
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task VerticesInForLoopConditionAndBody()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < mesh.vertices.Length; i++)
        {
            var v = mesh.vertices[i];
            var x = mesh.vertices[i] + mesh.vertices[i];
            var z = 2 * mesh.vertices.Length + mesh.vertices.Length;
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(9, 29)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] meshVertices = mesh.vertices;
        for (int i = 0; i < meshVertices.Length; i++)
        {
            var v = meshVertices[i];
            var x = meshVertices[i] + meshVertices[i];
            var z = 2 * meshVertices.Length + meshVertices.Length;
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task NormalsInWhileLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        int i = 0;
        while (i < mesh.normals.Length)
        {
            i++;
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(10, 20)
			.WithArguments("normals");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        int i = 0;
        Vector3[] meshNormals = mesh.normals;
        while (i < meshNormals.Length)
        {
            i++;
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task ColorsInForEachLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        foreach (var c in mesh.colors)
        {
            // some work
        }
    }
}
";

		// Note: foreach evaluates the collection expression only once at the start,
		// so this is actually not inside the loop body that repeats.
		// We should NOT report this case.
		await VerifyCSharpDiagnosticAsync(test);
	}

	[Fact]
	public async Task VerticesOutsideLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        var vertices = mesh.vertices;
        for (int i = 0; i < vertices.Length; i++)
        {
            // some work
        }
    }
}
";

		await VerifyCSharpDiagnosticAsync(test);
	}

	[Fact]
	public async Task MultiplePropertiesInLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < mesh.vertexCount; i++)
        {
            mesh.vertices[i] += mesh.normals[i] * Time.deltaTime;
        }
    }
}
";

		var diagnostic1 = ExpectDiagnostic()
			.WithLocation(11, 13)
			.WithArguments("vertices");

		var diagnostic2 = ExpectDiagnostic()
			.WithLocation(11, 33)
			.WithArguments("normals");

		await VerifyCSharpDiagnosticAsync(test, diagnostic1, diagnostic2);
	}

	[Fact]
	public async Task UvPropertyInLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < mesh.uv.Length; i++)
        {
            // some work
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(9, 29)
			.WithArguments("uv");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector2[] meshUv = mesh.uv;
        for (int i = 0; i < meshUv.Length; i++)
        {
            // some work
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task TangentsPropertyInLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < mesh.tangents.Length; i++)
        {
            // some work
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(9, 29)
			.WithArguments("tangents");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector4[] meshTangents = mesh.tangents;
        for (int i = 0; i < meshTangents.Length; i++)
        {
            // some work
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task DoWhileLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh meshLocal = GetComponent<MeshFilter>().mesh;
        int i = 0;
        do
        {
            var v = meshLocal.vertices[i];
            i++;
        } while (i < 10);
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(12, 21)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh meshLocal = GetComponent<MeshFilter>().mesh;
        int i = 0;
        Vector3[] meshLocalVertices = meshLocal.vertices;
        do
        {
            var v = meshLocalVertices[i];
            i++;
        } while (i < 10);
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task DoWhileLoopCondition()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        int i = 0;
        do
        {
            i++;
        } while (i < mesh.vertices.Length);
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(13, 22)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        int i = 0;
        Vector3[] meshVertices = mesh.vertices;
        do
        {
            i++;
        } while (i < meshVertices.Length);
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task VertexCountNotReported()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < mesh.vertexCount; i++)
        {
            // some work - using vertexCount is fine, no allocation
        }
    }
}
";

		// vertexCount is not an allocating property
		await VerifyCSharpDiagnosticAsync(test);
	}

	[Fact]
	public async Task VariableNameConflict()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        var meshVertices = new Vector3[0]; // already declared
        for (int i = 0; i < mesh.vertices.Length; i++)
        {
            // some work
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(10, 29)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        var meshVertices = new Vector3[0]; // already declared
        Vector3[] meshVertices1 = mesh.vertices;
        for (int i = 0; i < meshVertices1.Length; i++)
        {
            // some work
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task LocalFunctionDoesNotCrossLoopBoundary()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < 10; i++)
        {
            LocalFunction();
        }

        void LocalFunction()
        {
            // This is not inside the loop body from analyzer's perspective
            var v = mesh.vertices;
        }
    }
}
";

		// The local function is not considered inside the loop
		await VerifyCSharpDiagnosticAsync(test);
	}

	[Fact]
	public async Task LambdaDoesNotCrossLoopBoundary()
	{
		const string test = @"
using UnityEngine;
using System;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < 10; i++)
        {
            Action a = () => {
                // This is not inside the loop body from analyzer's perspective
                var v = mesh.vertices;
            };
        }
    }
}
";

		// The lambda is not considered inside the loop
		await VerifyCSharpDiagnosticAsync(test);
	}

	[Fact]
	public async Task VerticesInForLoopConditionTrivia()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        // loop start
        for (int i = 0; i < /* vertices access */ mesh.vertices.Length /* end access */; i++)
        {
            // some work
        }
        // loop end
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(10, 51)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] meshVertices = mesh.vertices;
        // loop start
        for (int i = 0; i < /* vertices access */ meshVertices.Length /* end access */; i++)
        {
            // some work
        }
        // loop end
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task SetterInLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] vertices = new Vector3[0];
        Color32[] colors = new Color32[0];
        for (int i = 0; i < 10; i++)
        {
            mesh.vertices = vertices;
            (mesh.colors32) = colors;
        }
    }
}
";

		// Setters are not allocating
		await VerifyCSharpDiagnosticAsync(test);
	}

	[Fact]
	public async Task SetterWithDeconstructionInLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] vertices = new Vector3[0];
        Vector3[] normals = new Vector3[0];
        for (int i = 0; i < 10; i++)
        {
            (mesh.vertices, mesh.normals) = (vertices, normals);
        }
    }
}
";

		await VerifyCSharpDiagnosticAsync(test);
	}

	[Fact]
	public async Task SetterBeforeGetterInLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] vertices = new Vector3[0];
        for (int i = 0; i < 10; i++)
        {
            mesh.vertices = vertices;
            var v = mesh.vertices[i];
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(13, 21)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);
	}

	[Fact]
	public async Task GetterAndSetterInLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        for (int i = 0; i < mesh.vertexCount; i++)
        {
            var vertices = mesh.vertices;
            vertices[i] += Vector3.up;
            mesh.vertices = vertices;
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(11, 28)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] meshVertices = mesh.vertices;
        for (int i = 0; i < mesh.vertexCount; i++)
        {
            var vertices = meshVertices;
            vertices[i] += Vector3.up;
            mesh.vertices = vertices;
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task ReceiverDeclaredInLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        foreach (var filter in GetComponentsInChildren<MeshFilter>())
        {
            var normals = filter.mesh.normals;
            Mesh mesh = filter.mesh;
            var vertices = mesh.vertices;
        }
    }
}
";

		// A different mesh is used on each iteration, so it cannot be cached before the loop
		await VerifyCSharpDiagnosticAsync(test);
	}

	[Fact]
	public async Task ReceiverAssignedInLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh[] meshes = new Mesh[0];
        Mesh mesh = null;
        for (int i = 0; i < meshes.Length; i++)
        {
            mesh = meshes[i];
            var vertices = mesh.vertices;
        }
    }
}
";

		await VerifyCSharpDiagnosticAsync(test);
	}

	[Fact]
	public async Task ReceiverDeclaredInOuterLoop()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        foreach (var filter in GetComponentsInChildren<MeshFilter>())
        {
            Mesh mesh = filter.mesh;
            for (int i = 0; i < mesh.vertices.Length; i++)
            {
                // some work
            }
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(11, 33)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        foreach (var filter in GetComponentsInChildren<MeshFilter>())
        {
            Mesh mesh = filter.mesh;
            Vector3[] meshVertices = mesh.vertices;
            for (int i = 0; i < meshVertices.Length; i++)
            {
                // some work
            }
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}

	[Fact]
	public async Task ReceiverUsingLoopVariable()
	{
		const string test = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh[] meshes = new Mesh[0];
        for (int i = 0; i < meshes.Length; i++)
        {
            var current = meshes[i].vertices;
            var first = meshes[0].vertices;
        }
    }
}
";

		var diagnostic = ExpectDiagnostic()
			.WithLocation(12, 25)
			.WithArguments("vertices");

		await VerifyCSharpDiagnosticAsync(test, diagnostic);

		const string fixedTest = @"
using UnityEngine;

class Camera : MonoBehaviour
{
    void Update()
    {
        Mesh[] meshes = new Mesh[0];
        Vector3[] meshVertices = meshes[0].vertices;
        for (int i = 0; i < meshes.Length; i++)
        {
            var current = meshes[i].vertices;
            var first = meshVertices;
        }
    }
}
";

		await VerifyCSharpFixAsync(test, fixedTest);
	}
}
