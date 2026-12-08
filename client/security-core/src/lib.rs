pub mod device_bootstrap;
pub mod onion;
pub mod panic_destruction;

pub const SECURITY_ABI_VERSION: u32 = 1;

#[no_mangle]
pub extern "C" fn anonchat_security_abi_version() -> u32 {
    SECURITY_ABI_VERSION
}

pub use device_bootstrap::{
    BootstrapArtifact, BootstrapError, DeviceBootstrapOutput, EncryptedDeviceMaterialStore,
    KeyMaterialProtector, bootstrap_or_load,
};

pub use panic_destruction::{PrivateKeyMaterial, SessionKeys, trigger_panic_destruction};

pub use onion::{
    OnionOrSelectError,
    cipher::{
        INNER_SIZE, LAYER_OVERHEAD, MAX_MESSAGE_BYTES, NUM_LAYERS, PACKET_SIZE, OnionError,
        build_onion_packet, build_onion_packet_str,
    },
    node_selector::{NodeChain, NodeSelectError, ProxyNode, fetch_and_select_chain, select_chain_from},
    fetch_and_encrypt_chain, select_and_encrypt,
};
