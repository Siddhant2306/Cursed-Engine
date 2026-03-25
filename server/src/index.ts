#!/usr/bin/env node
import { Server } from "@modelcontextprotocol/sdk/server/index.js";
import { StdioServerTransport } from "@modelcontextprotocol/sdk/server/stdio.js";
import {
  CallToolRequestSchema,
  ListToolsRequestSchema,
} from "@modelcontextprotocol/sdk/types.js";

const server = new Server(
  {
    name: "superpower-mcp",
    version: "0.1.0",
  },
  {
    capabilities: {
      tools: {},
    },
  }
);

// UNITY CONFIG
const UNITY_SERVER_URL = "http://localhost:8080/mcp";

/**
 * Forwarding function to talk to Unity
 */
async function callUnity(method: string, params: any) {
  try {
    // Determine the JSON-RPC method to use for the Unity-side MCP handler
    let unityMethod = method;
    let unityParams = params;

    if (method === "create_vfx" || method === "apply_physics_force" || method === "shoot_superpower" || method === "apply_instant_aura") {
      unityMethod = "tools/call";
      unityParams = {
        name: method,
        arguments: params
      };
    }

    const response = await fetch(UNITY_SERVER_URL, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        jsonrpc: "2.0",
        id: Date.now(),
        method: unityMethod,
        params: unityParams,
      }),
    });
    return await response.json();
  } catch (error) {
    return { error: { message: "Could not connect to Unity. Is it running?" } };
  }
}

server.setRequestHandler(ListToolsRequestSchema, async () => {
  return {
    tools: [
      {
        name: "shoot_superpower",
        description: "Creates and launches a superpower projectile. The AI chooses a specific visual prefab from the available VFX library to match the user's description.",
        inputSchema: {
          type: "object",
          properties: {
            abilityName: { type: "string" },
            visualPrefab: { 
              type: "string", 
              enum: [
                "FX_Fireball", 
                "FX_Weapon Effect", 
                "FX_LootDrop_Blue", 
                "FX_Purple_Hit_02", 
                "FX_LightPillar",
                "FX_Green_Hit",
                "FX_Magic Door_Gold",
                "FX_Orange_Slash_1",
                "FX_PinkCross_Up",
                "vfx_Electricity_01",
                "vfx_Explosion_01",
                "vfx_Explosion_02",
                "vfx_Flames_01",
                "vfx_Flamethrower_01",
                "vfx_Flamethrower_02",
                "vfx_Heal_01",
                "vfx_Heal_02",
                "vfx_Hyperdrive_01",
                "vfx_Impact_01",
                "vfx_Implosion_01",
                "vfx_Lightning_01",
                "vfx_Lightning_02",
                "vfx_LootDrop_01",
                "vfx_LootDrop_02",
                "vfx_MeteorRain_01",
                "vfx_MeteorRain_02",
                "vfx_MuzzleFlash_01",
                "vfx_MuzzleFlash_02",
                "vfx_Portal_01",
                "vfx_Portal_02",
                "vfx_Projectile_01",
                "vfx_Projectile_02",
                "vfx_Rain_01",
                "vfx_Rain_02",
                "vfx_Shield_01",
                "vfx_Shockwave_01",
                "vfx_Smoke_01",
                "vfx_Sparks_01",
                "vfx_Tornado_01"
              ],
              description: "Pick the specific visual model that best fits the superpower's theme."
            },
            secondaryVisualPrefab: {
              type: "string",
              enum: [
                "none",
                "FX_Fireball", 
                "FX_Weapon Effect", 
                "vfx_Electricity_01",
                "vfx_Lightning_01",
                "vfx_Explosion_01",
                "vfx_Sparks_01",
                "FX_Purple_Hit_02"
              ],
              description: "Optional: Add a second visual effect to the same projectile (e.g., adding lightning to a tornado)."
            },
            color: { type: "string", description: "Hex color to tint the effect" },
            intensity: { type: "number", description: "1-10 scale" },
            forceType: { type: "string", enum: ["push", "pull"] },
            launchSpeed: { type: "number" },
            blastRadius: { type: "number" },
            blastStrength: { type: "number" }
          },
          required: ["visualPrefab", "color", "forceType", "intensity", "launchSpeed", "blastRadius", "blastStrength"],
        },
      },
      {
        name: "apply_instant_aura",
        description: "Instant AoE effect. AI selects the visual prefab.",
        inputSchema: {
          type: "object",
          properties: {
            visualPrefab: { 
              type: "string", 
              enum: [
                "FX_Fireball", 
                "FX_Weapon Effect", 
                "FX_LootDrop_Blue", 
                "FX_Purple_Hit_02", 
                "FX_LightPillar",
                "FX_Green_Hit",
                "FX_Magic Door_Gold",
                "FX_Orange_Slash_1",
                "FX_PinkCross_Up",
                "vfx_Electricity_01",
                "vfx_Explosion_01",
                "vfx_Explosion_02",
                "vfx_Flames_01",
                "vfx_Flamethrower_01",
                "vfx_Flamethrower_02",
                "vfx_Heal_01",
                "vfx_Heal_02",
                "vfx_Hyperdrive_01",
                "vfx_Impact_01",
                "vfx_Implosion_01",
                "vfx_Lightning_01",
                "vfx_Lightning_02",
                "vfx_LootDrop_01",
                "vfx_LootDrop_02",
                "vfx_MeteorRain_01",
                "vfx_MeteorRain_02",
                "vfx_MuzzleFlash_01",
                "vfx_MuzzleFlash_02",
                "vfx_Portal_01",
                "vfx_Portal_02",
                "vfx_Projectile_01",
                "vfx_Projectile_02",
                "vfx_Rain_01",
                "vfx_Rain_02",
                "vfx_Shield_01",
                "vfx_Shockwave_01",
                "vfx_Smoke_01",
                "vfx_Sparks_01",
                "vfx_Tornado_01"
              ] 
            },
            color: { type: "string" },
            radius: { type: "number" },
            forceType: { type: "string", enum: ["push", "pull"] },
            magnitude: { type: "number" }
          },
          required: ["visualPrefab", "color", "radius", "forceType", "magnitude"]
        }
      }
    ],
  };
});

server.setRequestHandler(CallToolRequestSchema, async (request) => {
  const { name, arguments: args } = request.params;
  
  console.error(`AI is invoking tool: ${name} with creative parameters:`, JSON.stringify(args, null, 2));

  const result: any = await callUnity(name, args);

  if (result.error) {
    return {
      isError: true,
      content: [{ type: "text", text: `Error: ${result.error.message}` }],
    };
  }

  return {
    content: [{ type: "text", text: `Unity has manifested the ability: ${args?.abilityName || 'Superpower'}. Response: ${JSON.stringify(result.result || result)}` }],
  };
});

async function main() {
  const transport = new StdioServerTransport();
  await server.connect(transport);
}

main().catch(console.error);
