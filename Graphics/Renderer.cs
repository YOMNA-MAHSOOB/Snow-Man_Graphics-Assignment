/*
 
 
Yomna Mahsoob Kobesy Abdelghafar 
2023170708
cs
level 3
section 6
 
 */


//include GLM library
using GlmNet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Tao.OpenGl;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.AxHost;

namespace Graphics
{
    class Renderer
    {
        Shader sh;

        uint snowManBufferID;
        uint xyzAxesBufferID;
        uint snowFlasksBufferID;
        uint HatBufferID;
        uint MoonBufferID;

        uint groudTxtBufferID;


        //3D Drawing
        mat4 ModelMatrix;
        mat4 ViewMatrix;
        mat4 ProjectionMatrix;

        int ShaderModelMatrixID;
        int ShaderViewMatrixID;
        int ShaderProjectionMatrixID;


        int CIRCLE_EDGES = 30;
        const float rotationSpeed = 1f;
        float rotationAngle = 0;

        public float translationX = 0,
                     translationY = 0,
                     translationZ = 0;

        Stopwatch timer = Stopwatch.StartNew();

        vec3 snowManCenter = new vec3(0, -0.7f, -3);
        vec3 scale = new vec3(1, 1, 1);

        Texture ground_txt;
        public void Initialize()
        {

            
            string projectPath = Directory.GetParent(Environment.CurrentDirectory).Parent.FullName;

            ground_txt = new Texture(projectPath + "\\Textures\\snow.jfif", 1);
            sh = new Shader(projectPath + "\\Shaders\\SimpleVertexShader.vertexshader", projectPath + "\\Shaders\\SimpleFragmentShader.fragmentshader");
            // Sky blue background
            Gl.glClearColor(0.53f, 0.81f, 0.98f, 1.0f);
            float[] snowMan = {
            //BODY BOTTOM  Front (0)
            -0.6f, -2.0f, -2.1f,  1,1,1,
             0.6f, -2.0f, -2.1f,  1,1,1,
             0.6f, -0.8f, -2.1f,  1,1,1,
            -0.6f, -0.8f, -2.1f,  1,1,1,
            // Back (4)
             0.6f, -2.0f, -3.1f,  1,1,1,
            -0.6f, -2.0f, -3.1f,  1,1,1,
            -0.6f, -0.8f, -3.1f,  1,1,1,
             0.6f, -0.8f, -3.1f,  1,1,1,
            // Left (8)
            -0.6f, -2.0f, -3.1f,  1,1,1,
            -0.6f, -2.0f, -2.1f,  1,1,1,
            -0.6f, -0.8f, -2.1f,  1,1,1,
            -0.6f, -0.8f, -3.1f,  1,1,1,
            // Right (12)
             0.6f, -2.0f, -2.1f,  1,1,1,
             0.6f, -2.0f, -3.1f,  1,1,1,
             0.6f, -0.8f, -3.1f,  1,1,1,
             0.6f, -0.8f, -2.1f,  1,1,1,
            // Top (16)
            -0.6f, -0.8f, -2.1f,  1,1,1,
             0.6f, -0.8f, -2.1f,  1,1,1,
             0.6f, -0.8f, -3.1f,  1,1,1,
            -0.6f, -0.8f, -3.1f,  1,1,1,
            // Bottom (20)
            -0.6f, -2.0f, -3.1f,  1,1,1,
             0.6f, -2.0f, -3.1f,  1,1,1,
             0.6f, -2.0f, -2.1f,  1,1,1,
            -0.6f, -2.0f, -2.1f,  1,1,1,

            //BODY MIDDLE  Front (24)
            -0.45f, -0.8f, -2.15f,  1,1,1,
             0.45f, -0.8f, -2.15f,  1,1,1,
             0.45f,  0.2f, -2.15f,  1,1,1,
            -0.45f,  0.2f, -2.15f,  1,1,1,
            // Back (28)
             0.45f, -0.8f, -3.05f,  1,1,1,
            -0.45f, -0.8f, -3.05f,  1,1,1,
            -0.45f,  0.2f, -3.05f,  1,1,1,
             0.45f,  0.2f, -3.05f,  1,1,1,
            // Left (32)
            -0.45f, -0.8f, -3.05f,  1,1,1,
            -0.45f, -0.8f, -2.15f,  1,1,1,
            -0.45f,  0.2f, -2.15f,  1,1,1,
            -0.45f,  0.2f, -3.05f,  1,1,1,
            // Right (36)
             0.45f, -0.8f, -2.15f,  1,1,1,
             0.45f, -0.8f, -3.05f,  1,1,1,
             0.45f,  0.2f, -3.05f,  1,1,1,
             0.45f,  0.2f, -2.15f,  1,1,1,
            // Top (40)
            -0.45f,  0.2f, -2.15f,  1,1,1,
             0.45f,  0.2f, -2.15f,  1,1,1,
             0.45f,  0.2f, -3.05f,  1,1,1,
            -0.45f,  0.2f, -3.05f,  1,1,1,
            // Bottom (44)
            -0.45f, -0.8f, -3.05f,  1,1,1,
             0.45f, -0.8f, -3.05f,  1,1,1,
             0.45f, -0.8f, -2.15f,  1,1,1,
            -0.45f, -0.8f, -2.15f,  1,1,1,

            //  HEAD - 6 faces box (48) 
            -0.3f,  0.2f, -2.3f,  1,1,1,
             0.3f,  0.2f, -2.3f,  1,1,1,
             0.3f,  0.8f, -2.3f,  1,1,1,
            -0.3f,  0.8f, -2.3f,  1,1,1,
            // Back (52)
             0.3f,  0.2f, -2.9f,  1,1,1,
            -0.3f,  0.2f, -2.9f,  1,1,1,
            -0.3f,  0.8f, -2.9f,  1,1,1,
             0.3f,  0.8f, -2.9f,  1,1,1,
            // Left (56)
            -0.3f,  0.2f, -2.9f,  1,1,1,
            -0.3f,  0.2f, -2.3f,  1,1,1,
            -0.3f,  0.8f, -2.3f,  1,1,1,
            -0.3f,  0.8f, -2.9f,  1,1,1,
            // Right (60)
             0.3f,  0.2f, -2.3f,  1,1,1,
             0.3f,  0.2f, -2.9f,  1,1,1,
             0.3f,  0.8f, -2.9f,  1,1,1,
             0.3f,  0.8f, -2.3f,  1,1,1,
            // Top (64)
            -0.3f,  0.8f, -2.3f,  1,1,1,
             0.3f,  0.8f, -2.3f,  1,1,1,
             0.3f,  0.8f, -2.9f,  1,1,1,
            -0.3f,  0.8f, -2.9f,  1,1,1,
            // Bottom (68)
            -0.3f,  0.2f, -2.9f,  1,1,1,
             0.3f,  0.2f, -2.9f,  1,1,1,
             0.3f,  0.2f, -2.3f,  1,1,1,
            -0.3f,  0.2f, -2.3f,  1,1,1,
            //  EYES (72)
           -0.12f, 0.65f, -2.29f,  0.01f, 0.01f, 0.01f, 
            0.12f, 0.65f, -2.29f,  0.01f, 0.01f, 0.01f,
            // BUTTONS (74) 
             0.0f, -0.1f,  -2.14f,  0.2f,0.2f,0.2f,
             0.0f, -0.4f,  -2.14f,  0.2f,0.2f,0.2f,
             0.0f, -0.7f,  -2.14f,  0.2f,0.2f,0.2f,

            //NOSE (77) 
            -0.07f, 0.55f, -2.29f,  1,0.5f,0,
             0.07f, 0.55f, -2.29f,  1,0.5f,0,
             0.0f,  0.55f, -2.0f,   1,0.6f,0,

            //ARMS (80)  Left arm (80)
            -0.3f,  0.0f, -2.6f,   0.4f,0.2f,0.1f,
            -1.2f,  0.4f, -2.6f,   0.4f,0.2f,0.1f,
            // Right arm (82)
             0.3f,  0.0f, -2.6f,   0.4f,0.2f,0.1f,
             1.2f,  0.4f, -2.6f,   0.4f,0.2f,0.1f,
            // Left branch (84)
            -1.0f,  0.2f, -2.6f,   0.4f,0.2f,0.1f,
            -1.3f,  0.5f, -2.6f,   0.4f,0.2f,0.1f,
            // Right branch (86)
             1.0f,  0.2f, -2.6f,   0.4f,0.2f,0.1f,
             1.3f,  0.5f, -2.6f,   0.4f,0.2f,0.1f,

             // SCARF  index 88 - GL_LINE_LOOP or GL_TRIANGLE_STRIP
            -0.3f,  0.15f, -2.3f,   0.9f, 0.1f, 0.1f,
             0.3f,  0.15f, -2.3f,   0.9f, 0.1f, 0.1f,
             0.3f,  0.15f, -2.9f,   0.9f, 0.1f, 0.1f,
            -0.3f,  0.15f, -2.9f,   0.9f, 0.1f, 0.1f,
            -0.3f,  0.25f, -2.3f,   0.8f, 0.0f, 0.0f,
             0.3f,  0.25f, -2.3f,   0.8f, 0.0f, 0.0f,
             0.3f,  0.25f, -2.9f,   0.8f, 0.0f, 0.0f,
            -0.3f,  0.25f, -2.9f,   0.8f, 0.0f, 0.0f,
            };
            float[] hat = {
                //HAT BRIM (base) - 6 faces Front (0)
                -0.5f,  0.8f, -2.3f,   0.1f,0.1f,0.1f,
                 0.5f,  0.8f, -2.3f,   0.1f,0.1f,0.1f,
                 0.5f,  0.9f, -2.3f,   0.15f,0.15f,0.15f,
                -0.5f,  0.9f, -2.3f,   0.15f,0.15f,0.15f,
                // Back (4)
                 0.5f,  0.8f, -2.9f,   0.1f,0.1f,0.1f,
                -0.5f,  0.8f, -2.9f,   0.1f,0.1f,0.1f,
                -0.5f,  0.9f, -2.9f,   0.15f,0.15f,0.15f,
                 0.5f,  0.9f, -2.9f,   0.15f,0.15f,0.15f,
                // Left (8)
                -0.5f,  0.8f, -2.9f,   0.1f,0.1f,0.1f,
                -0.5f,  0.8f, -2.3f,   0.1f,0.1f,0.1f,
                -0.5f,  0.9f, -2.3f,   0.15f,0.15f,0.15f,
                -0.5f,  0.9f, -2.9f,   0.15f,0.15f,0.15f,
                // Right (12)
                 0.5f,  0.8f, -2.3f,   0.1f,0.1f,0.1f,
                 0.5f,  0.8f, -2.9f,   0.1f,0.1f,0.1f,
                 0.5f,  0.9f, -2.9f,   0.15f,0.15f,0.15f,
                 0.5f,  0.9f, -2.3f,   0.15f,0.15f,0.15f,
                // Top (16)
                -0.5f,  0.9f, -2.3f,   0.15f,0.15f,0.15f,
                 0.5f,  0.9f, -2.3f,   0.15f,0.15f,0.15f,
                 0.5f,  0.9f, -2.9f,   0.15f,0.15f,0.15f,
                -0.5f,  0.9f, -2.9f,   0.15f,0.15f,0.15f,
                // Bottom (20)
                -0.5f,  0.8f, -2.9f,   0.1f,0.1f,0.1f,
                 0.5f,  0.8f, -2.9f,   0.1f,0.1f,0.1f,
                 0.5f,  0.8f, -2.3f,   0.1f,0.1f,0.1f,
                -0.5f,  0.8f, -2.3f,   0.1f,0.1f,0.1f,

                //HAT TOP - 5 faces  Front (24)
                -0.28f, 0.9f,  -2.42f,  0.08f,0.08f,0.08f,
                 0.28f, 0.9f,  -2.42f,  0.08f,0.08f,0.08f,
                 0.28f, 1.35f, -2.42f,  0.12f,0.12f,0.12f,
                -0.28f, 1.35f, -2.42f,  0.12f,0.12f,0.12f,
                // Back (28)
                 0.28f, 0.9f,  -2.78f,  0.08f,0.08f,0.08f,
                -0.28f, 0.9f,  -2.78f,  0.08f,0.08f,0.08f,
                -0.28f, 1.35f, -2.78f,  0.12f,0.12f,0.12f,
                 0.28f, 1.35f, -2.78f,  0.12f,0.12f,0.12f,
                // Left (32)
                -0.28f, 0.9f,  -2.78f,  0.08f,0.08f,0.08f,
                -0.28f, 0.9f,  -2.42f,  0.08f,0.08f,0.08f,
                -0.28f, 1.35f, -2.42f,  0.12f,0.12f,0.12f,
                -0.28f, 1.35f, -2.78f,  0.12f,0.12f,0.12f,
                // Right (36)
                 0.28f, 0.9f,  -2.42f,  0.08f,0.08f,0.08f,
                 0.28f, 0.9f,  -2.78f,  0.08f,0.08f,0.08f,
                 0.28f, 1.35f, -2.78f,  0.12f,0.12f,0.12f,
                 0.28f, 1.35f, -2.42f,  0.12f,0.12f,0.12f,
                // Top (40)
                -0.28f, 1.35f, -2.42f,  0.12f,0.12f,0.12f,
                 0.28f, 1.35f, -2.42f,  0.12f,0.12f,0.12f,
                 0.28f, 1.35f, -2.78f,  0.12f,0.12f,0.12f,
                -0.28f, 1.35f, -2.78f,  0.12f,0.12f,0.12f,

                //  HAT BAND (44)
                -0.28f, 1.0f,  -2.41f,   0.8f,0.1f,0.1f,
                 0.28f, 1.0f,  -2.41f,   0.8f,0.1f,0.1f,
                 0.28f, 1.0f,  -2.79f,   0.8f,0.1f,0.1f,
                -0.28f, 1.0f,  -2.79f,   0.8f,0.1f,0.1f,
                 0.28f, 1.15f, -2.41f,   0.8f,0.1f,0.1f,
                -0.28f, 1.15f, -2.41f,   0.8f,0.1f,0.1f,
                -0.28f, 1.15f, -2.79f,   0.8f,0.1f,0.1f,
                 0.28f, 1.15f, -2.79f,   0.8f,0.1f,0.1f,
                };
            float[] snowFlasks ={ 
            // SNOWF
            // index 0, count 6 Layer 1
            -1.5f,  1.5f, -3.5f,   1.0f, 1.0f, 1.0f,
             1.3f,  1.2f, -3.5f,   1.0f, 1.0f, 1.0f,
            -0.9f,  1.8f, -3.5f,   1.0f, 1.0f, 1.0f,
             1.7f,  0.8f, -3.5f,   1.0f, 1.0f, 1.0f,
             0.5f,  2.0f, -3.5f,   1.0f, 1.0f, 1.0f,
            -1.8f,  0.5f, -3.5f,   1.0f, 1.0f, 1.0f,

            // Layer 2  index 6 ,6
            -1.2f,  0.3f, -4.0f,   0.95f, 0.95f, 1.0f,
             0.8f,  1.6f, -4.0f,   0.95f, 0.95f, 1.0f,
            -0.4f,  0.6f, -4.0f,   0.95f, 0.95f, 1.0f,
             1.5f,  1.9f, -4.0f,   0.95f, 0.95f, 1.0f,
             0.2f,  0.4f, -4.0f,   0.95f, 0.95f, 1.0f,
            -1.6f,  1.7f, -4.0f,   0.95f, 0.95f, 1.0f,

            // Layer 3 index 12,6
            -0.6f,  2.1f, -5.0f,   0.9f, 0.9f, 1.0f,
             1.1f,  0.3f, -5.0f,   0.9f, 0.9f, 1.0f,
            -1.9f,  1.1f, -5.0f,   0.9f, 0.9f, 1.0f,
             0.7f,  2.2f, -5.0f,   0.9f, 0.9f, 1.0f,
            -0.3f,  1.4f, -5.0f,   0.9f, 0.9f, 1.0f,
             1.9f,  1.5f, -5.0f,   0.9f, 0.9f, 1.0f,



        };
            float[] xyzAxesVertices = {
		        //x
		        0.0f, 0.0f, 0.0f, 1.0f, 0.0f, 0.0f, //R
		        10.0f, 0.0f, 0.0f, 1.0f, 0.0f, 0.0f, //R
		        //y
	            0.0f, 0.0f, 0.0f, 0.0f, 1.0f, 0.0f, //G
		        0.0f, 10.0f, 0.0f, 0.0f, 1.0f, 0.0f, //G
		        //z
	            0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 1.0f,  //B
		        0.0f, 0.0f, -10.0f, 0.0f, 0.0f, 1.0f,  //B
            };
            float[] moon = {
                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.08f, 0f, 0f,  1f,1f,0.8f,
                 0.078f, 0.016f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.078f, 0.016f, 0f, 1f,1f,0.8f,
                 0.070f, 0.035f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.070f, 0.035f, 0f, 1f,1f,0.8f,
                 0.056f, 0.056f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.056f, 0.056f, 0f, 1f,1f,0.8f,
                 0.035f, 0.070f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.035f, 0.070f, 0f, 1f,1f,0.8f,
                 0.016f, 0.078f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.016f, 0.078f, 0f, 1f,1f,0.8f,
                 0f,     0.08f,  0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0f,     0.08f,  0f, 1f,1f,0.8f,
                 -0.016f, 0.078f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.016f, 0.078f, 0f, 1f,1f,0.8f,
                 -0.035f, 0.070f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.035f, 0.070f, 0f, 1f,1f,0.8f,
                 -0.056f, 0.056f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.056f, 0.056f, 0f, 1f,1f,0.8f,
                 -0.070f, 0.035f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.070f, 0.035f, 0f, 1f,1f,0.8f,
                 -0.078f, 0.016f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.078f, 0.016f, 0f, 1f,1f,0.8f,
                 -0.08f,  0f,    0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.08f,  0f,    0f, 1f,1f,0.8f,
                 -0.078f,-0.016f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.078f,-0.016f, 0f, 1f,1f,0.8f,
                 -0.070f,-0.035f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.070f,-0.035f, 0f, 1f,1f,0.8f,
                 -0.056f,-0.056f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.056f,-0.056f, 0f, 1f,1f,0.8f,
                 -0.035f,-0.070f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.035f,-0.070f, 0f, 1f,1f,0.8f,
                 -0.016f,-0.078f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 -0.016f,-0.078f, 0f, 1f,1f,0.8f,
                 0f,    -0.08f,  0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0f,    -0.08f,  0f, 1f,1f,0.8f,
                 0.016f,-0.078f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.016f,-0.078f, 0f, 1f,1f,0.8f,
                 0.035f,-0.070f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.035f,-0.070f, 0f, 1f,1f,0.8f,
                 0.056f,-0.056f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.056f,-0.056f, 0f, 1f,1f,0.8f,
                 0.070f,-0.035f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.070f,-0.035f, 0f, 1f,1f,0.8f,
                 0.078f,-0.016f, 0f, 1f,1f,0.8f,

                 0f, 0f, 0f,   1f,1f,0.8f,
                 0.078f,-0.016f, 0f, 1f,1f,0.8f,
                 0.08f,  0f,    0f, 1f,1f,0.8f,
            };
            float[] ground = {
                -15.0f, -2.0f, 5.0f,   
                 0, 0, 0,
                 0, 0,

                 15.0f, -2.5f, -5.0f,  
                 0, 0, 0,
                 1, 1,

                -15.0f, -2.5f, -5.0f,
                 0, 0, 0,
                 1, 0,

                 15.0f, -2.5f, 5.0f,
                 0, 0, 0,
                 0, 1,

                -15.0f, -2.5f, 5.0f,
                 0, 0, 0,
                 0, 0,

                 15.0f, -2.5f, -5.0f,
                 0, 0, 0,
                 1, 1
            };
            groudTxtBufferID = GPU.GenerateBuffer(ground);
            MoonBufferID = GPU.GenerateBuffer(moon);
            snowManBufferID = GPU.GenerateBuffer(snowMan);
            xyzAxesBufferID = GPU.GenerateBuffer(xyzAxesVertices);
            snowFlasksBufferID = GPU.GenerateBuffer(snowFlasks);
            HatBufferID = GPU.GenerateBuffer(hat);

            // View matrix 
            ViewMatrix = glm.lookAt(
                        new vec3(0, 0.1f, 2), // Camera is at (0,0.1f,2), in World Space
                        new vec3(0, 0, -1), // and looks at the origin
                        new vec3(0, 1, 0)  // Head is up (set to 0,-1,0 to look upside-down)
                );
            // Model Matrix Initialization
            ModelMatrix = new mat4(1);

            //ProjectionMatrix = glm.perspective(FOV, Width / Height, Near, Far);
            ProjectionMatrix = glm.perspective(45.0f, 4.0f / 3.0f, 0.1f, 100.0f);

            // Our MVP matrix which is a multiplication of our 3 matrices 
            sh.UseShader();


            //Get a handle for our "MVP" uniform (the holder we created in the vertex shader)
            ShaderModelMatrixID = Gl.glGetUniformLocation(sh.ID, "modelMatrix");
            ShaderViewMatrixID = Gl.glGetUniformLocation(sh.ID, "viewMatrix");
            ShaderProjectionMatrixID = Gl.glGetUniformLocation(sh.ID, "projectionMatrix");

            Gl.glUniformMatrix4fv(ShaderViewMatrixID, 1, Gl.GL_FALSE, ViewMatrix.to_array());
            Gl.glUniformMatrix4fv(ShaderProjectionMatrixID, 1, Gl.GL_FALSE, ProjectionMatrix.to_array());

            timer.Start();
        }

        public float[] circle(float centerx, float centery, float centerz, float radius, float R, float G, float B)
        {
            List<float> vertices = new List<float>();
            float step = (float)(2 * Math.PI) / CIRCLE_EDGES;
            float angle = 0.0f;
            while (angle < 2 * Math.PI)
            {
                float x = centerx + (float)(radius * Math.Cos(angle));
                float y = centery + (float)(radius * Math.Sin(angle));
                vertices.AddRange(new float[] { x, y, centerz, R, G, B });
                angle += step;

            }
            return vertices.ToArray();
        }

        public void Draw()
        {
            sh.UseShader();
            Gl.glClear(Gl.GL_COLOR_BUFFER_BIT);

            

            #region XYZ axis
            Gl.glBindBuffer(Gl.GL_ARRAY_BUFFER, xyzAxesBufferID);

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, new mat4(1).to_array()); // Identity

            Gl.glEnableVertexAttribArray(0);
            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)0);
            Gl.glEnableVertexAttribArray(1);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)(3 * sizeof(float)));

            //Gl.glDrawArrays(Gl.GL_LINES, 0, 6);

            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);

            #endregion

            #region  snow man details
            Gl.glBindBuffer(Gl.GL_ARRAY_BUFFER, snowManBufferID);

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, ModelMatrix.to_array());

            Gl.glEnableVertexAttribArray(0);
            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)0);
            Gl.glEnableVertexAttribArray(1);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)(3 * sizeof(float)));
            //  Body bottom 6 faces
            Gl.glDrawArrays(Gl.GL_QUADS, 0, 4);   // Front face
            Gl.glDrawArrays(Gl.GL_QUADS, 4, 4);   // Back
            Gl.glDrawArrays(Gl.GL_QUADS, 8, 4);   // Left
            Gl.glDrawArrays(Gl.GL_QUADS, 12, 4);  // Right
            Gl.glDrawArrays(Gl.GL_QUADS, 16, 4);  // Top
            Gl.glDrawArrays(Gl.GL_QUADS, 20, 4);  // Bottom

            //  Body Middle - 6 faces
            Gl.glDrawArrays(Gl.GL_QUADS, 24, 4);  
            Gl.glDrawArrays(Gl.GL_QUADS, 28, 4);  
            Gl.glDrawArrays(Gl.GL_QUADS, 32, 4);  
            Gl.glDrawArrays(Gl.GL_QUADS, 36, 4);  
            Gl.glDrawArrays(Gl.GL_QUADS, 40, 4); 
            Gl.glDrawArrays(Gl.GL_QUADS, 44, 4);  
            // Head - 6 faces
            Gl.glDrawArrays(Gl.GL_QUADS, 48, 4); 
            Gl.glDrawArrays(Gl.GL_QUADS, 52, 4);  
            Gl.glDrawArrays(Gl.GL_QUADS, 56, 4);  
            Gl.glDrawArrays(Gl.GL_QUADS, 60, 4);  
            Gl.glDrawArrays(Gl.GL_QUADS, 64, 4);  
            Gl.glDrawArrays(Gl.GL_QUADS, 68, 4);  

            // Eyes
            Gl.glPointSize(8);
            Gl.glDrawArrays(Gl.GL_POINTS, 72, 2);

            // Buttons
            Gl.glPointSize(10);
            Gl.glDrawArrays(Gl.GL_POINTS, 74, 3);

            // Nose
            Gl.glDrawArrays(Gl.GL_TRIANGLES, 77, 3);

            // Arms
            Gl.glDrawArrays(Gl.GL_LINES, 80, 2);
            Gl.glDrawArrays(Gl.GL_LINES, 82, 2);
            Gl.glDrawArrays(Gl.GL_LINES, 84, 2);
            Gl.glDrawArrays(Gl.GL_LINES, 86, 2);

            Gl.glDrawArrays(Gl.GL_TRIANGLE_STRIP, 88, 8);
            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);

            #endregion


            #region moon
            Gl.glBindBuffer(Gl.GL_ARRAY_BUFFER, MoonBufferID);

            mat4 moonMatrix = new mat4(1);
            moonMatrix = glm.translate(moonMatrix,new vec3(2.5f, 2.5f, -3.0f));
            moonMatrix = glm.scale(moonMatrix, new vec3(6f, 6f, 6f));             
            

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, moonMatrix.to_array());

            Gl.glEnableVertexAttribArray(0);
            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)0);
            Gl.glEnableVertexAttribArray(1);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)(3 * sizeof(float)));

            Gl.glDrawArrays(Gl.GL_TRIANGLES, 0, 72);

            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);
            #endregion
            #region hat
            Gl.glBindBuffer(Gl.GL_ARRAY_BUFFER, HatBufferID);

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, ModelMatrix.to_array());

            Gl.glEnableVertexAttribArray(0);
            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)0);
            Gl.glEnableVertexAttribArray(1);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)(3 * sizeof(float)));

            // Hat
            
            Gl.glDrawArrays(Gl.GL_QUADS, 0, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 4, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 8, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 12, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 16, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 20, 4);

            // Hat top
            Gl.glDrawArrays(Gl.GL_QUADS, 24, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 28, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 32, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 36, 4);
            Gl.glDrawArrays(Gl.GL_QUADS, 40, 4);

            // Hat band
            Gl.glLineWidth(4);
            Gl.glDrawArrays(Gl.GL_QUADS, 44, 4); // front band
            Gl.glDrawArrays(Gl.GL_QUADS, 48, 4); // back band    // hat band

            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);

            #endregion

            #region Snowflakes
            Gl.glBindBuffer(Gl.GL_ARRAY_BUFFER, snowFlasksBufferID);

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, ModelMatrix.to_array());

            Gl.glEnableVertexAttribArray(0);
            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)0);
            Gl.glEnableVertexAttribArray(1);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)(3 * sizeof(float)));

            Gl.glPointSize(5);
            Gl.glDrawArrays(Gl.GL_POINTS, 0, 6);    // layer 1
            Gl.glDrawArrays(Gl.GL_POINTS, 6, 6);    // layer 2
            Gl.glPointSize(3);
            Gl.glDrawArrays(Gl.GL_POINTS, 12, 6);    // layer 3



            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);
            #endregion

            #region ground
            Gl.glBindBuffer(Gl.GL_ARRAY_BUFFER, groudTxtBufferID);

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, new mat4(1).to_array());
            ground_txt.Bind();

            Gl.glEnableVertexAttribArray(0);
            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 8 * sizeof(float), (IntPtr)0); 

            Gl.glEnableVertexAttribArray(1);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 8 * sizeof(float), (IntPtr)(3 * sizeof(float)));  

            Gl.glEnableVertexAttribArray(2);
            Gl.glVertexAttribPointer(2, 2, Gl.GL_FLOAT, Gl.GL_FALSE, 8 * sizeof(float), (IntPtr)(6 * sizeof(float))); 

            Gl.glDrawArrays(Gl.GL_TRIANGLES, 0, 6);  

            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);
            Gl.glDisableVertexAttribArray(2);
            #endregion
        }

        public void animation_keyBoard(char k)
        {
            float speed = 1.8f;

            if (k == 'd')
                translationX += speed;
            if (k == 'a')
                translationX -= speed;

            if (k == 'w')
                translationY += speed;
            if (k == 's')
                translationY -= speed;

            if (k == 'z')
                translationZ += speed;
            if (k == 'c')
                translationZ -= speed;
            if (k == 'k')
            {
                scale.x *= 1.2f;
                scale.y *= 1.2f;
                scale.z *= 1.2f;
            }
            if (k == 'j')
            {
                scale.x /= 1.2f;
                scale.y /= 1.2f;
                scale.z /= 1.2f;
            }
        }

        /// //////////////// milstoooooon 2222222222222

        public void Update()
        {
            timer.Stop();
            float deltaTime = timer.ElapsedMilliseconds / 1000.0f;
            rotationAngle += deltaTime * rotationSpeed;
            



            List<mat4> transformations = new List<mat4>()
    {
        glm.translate(new mat4 (1), -1*snowManCenter),
        glm.rotate(rotationAngle,new vec3(0,1,0)),
        glm.translate(new mat4 (1), snowManCenter),
        glm.translate(new mat4(1), new vec3(translationX, translationY, translationZ)),
        glm.scale(new mat4(1), scale),

    };




            ModelMatrix = MathHelper.MultiplyMatrices(transformations);

            timer.Reset();
            timer.Start();
        }

        public void CleanUp()
        {
            sh.DestroyShader();
        }
    }
}
